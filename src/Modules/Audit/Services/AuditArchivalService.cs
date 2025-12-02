using System.IO.Compression;
using AgencyCardPro.Modules.Audit.Data;
using AgencyCardPro.Services.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// Configuration settings for audit archival.
/// </summary>
public class AuditSettings
{
    public const string SectionName = "Audit";
    
    /// <summary>
    /// Number of months to retain audit logs before archival.
    /// Default: 3 months.
    /// </summary>
    public int RetentionMonths { get; set; } = 3;
    
    /// <summary>
    /// Hour of the day (0-23 UTC) when archival runs.
    /// Default: 2 (2 AM UTC).
    /// </summary>
    public int ArchiveHour { get; set; } = 2;
    
    /// <summary>
    /// Whether automatic archival is enabled.
    /// Default: true.
    /// </summary>
    public bool EnableAutoArchival { get; set; } = true;
    
    /// <summary>
    /// Maximum number of archive files to keep in R2.
    /// Default: 20 (5 years worth at 3-month retention).
    /// </summary>
    public int MaxArchiveFiles { get; set; } = 20;
}

/// <summary>
/// Background service that archives audit database to R2 and cleans up old records.
/// 
/// Strategy:
/// 1. Creates a full backup of audit.db (snapshot)
/// 2. Compresses with gzip
/// 3. Uploads to R2 at audit-archives/audit-{yyyyMM}.db.gz
/// 4. Deletes temp files from disk after successful upload
/// 5. Removes only records older than cutoff date from live audit.db
/// 6. Runs VACUUM to reclaim disk space
/// 
/// Safety: Won't delete records if R2 upload fails.
/// </summary>
public class AuditArchivalService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AuditArchivalService> _logger;
    private readonly AuditSettings _settings;

    public AuditArchivalService(
        IServiceProvider serviceProvider,
        IOptions<AuditSettings> settings,
        ILogger<AuditArchivalService> logger)
    {
        _serviceProvider = serviceProvider;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.EnableAutoArchival)
        {
            _logger.LogInformation("Audit auto-archival is disabled");
            return;
        }
        
        _logger.LogInformation("Audit archival service started - runs daily at {Hour}:00 UTC", _settings.ArchiveHour);
        
        // Wait for app to fully initialize before checking for overdue records
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        
        if (stoppingToken.IsCancellationRequested)
            return;
        
        // Startup check: handle case where archival was missed due to deploys
        await CheckAndRunOverdueArchivalAsync(stoppingToken);
        
        // Main scheduling loop - efficient single wake-up per day
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var nextRun = GetNextRunTime(now);
            var delay = nextRun - now;
            
            _logger.LogInformation("Next audit archival scheduled for {NextRun} UTC ({Hours:F1} hours from now)", 
                nextRun, delay.TotalHours);
            
            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            
            if (stoppingToken.IsCancellationRequested)
                break;
                
            try
            {
                await ArchiveAndCleanupAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during scheduled audit archival");
            }
        }
    }
    
    /// <summary>
    /// Checks on startup if there are overdue records that need archival.
    /// This handles the case where the app is deployed frequently during business hours
    /// and the scheduled 3 AM archival never gets a chance to run.
    /// </summary>
    private async Task CheckAndRunOverdueArchivalAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
            var cutoffDate = DateTime.UtcNow.AddMonths(-_settings.RetentionMonths);
            
            var hasOverdueRecords = await dbContext.AuditLogs.AnyAsync(x => x.Timestamp < cutoffDate, stoppingToken)
                || await dbContext.LoginAudits.AnyAsync(x => x.Timestamp < cutoffDate, stoppingToken);
            
            if (hasOverdueRecords)
            {
                _logger.LogInformation("Found overdue audit records on startup - running archival now");
                await ArchiveAndCleanupAsync(stoppingToken);
            }
            else
            {
                _logger.LogDebug("No overdue audit records found on startup");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking for overdue audit records on startup");
            // Don't throw - let the scheduled archival handle it
        }
    }

    private DateTime GetNextRunTime(DateTime now)
    {
        var today = now.Date.AddHours(_settings.ArchiveHour);
        
        // If we haven't passed today's scheduled time, use it
        if (now < today)
            return today;
        
        // Otherwise schedule for tomorrow
        return today.AddDays(1);
    }

    private async Task ArchiveAndCleanupAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var r2Storage = scope.ServiceProvider.GetService<IR2StorageService>();
        
        // Safety: Don't proceed if R2 is not configured
        if (r2Storage == null)
        {
            _logger.LogWarning("R2 storage not configured - skipping audit archival");
            return;
        }
        
        var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
        var cutoffDate = DateTime.UtcNow.AddMonths(-_settings.RetentionMonths);
        
        // Check if there are any old records to archive
        var oldAuditCount = await dbContext.AuditLogs.CountAsync(x => x.Timestamp < cutoffDate, cancellationToken);
        var oldLoginCount = await dbContext.LoginAudits.CountAsync(x => x.Timestamp < cutoffDate, cancellationToken);
        
        if (oldAuditCount == 0 && oldLoginCount == 0)
        {
            _logger.LogInformation("No audit records older than {CutoffDate} to archive", cutoffDate);
            return;
        }
        
        _logger.LogInformation("Starting audit archival - {AuditCount} audit logs and {LoginCount} login audits older than {CutoffDate}",
            oldAuditCount, oldLoginCount, cutoffDate);
        
        // Step 1: Get the database file path
        var connectionString = dbContext.Database.GetConnectionString();
        var dbPath = ExtractDbPath(connectionString);
        
        if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath))
        {
            _logger.LogError("Could not locate audit database file at {Path}", dbPath);
            return;
        }
        
        // Step 2: Create a backup copy of the database (full snapshot)
        var archiveDate = DateTime.UtcNow;
        var tempBackupPath = Path.Combine(Path.GetTempPath(), $"audit-backup-{archiveDate:yyyyMMdd-HHmmss}.db");
        var compressedPath = tempBackupPath + ".gz";
        
        try
        {
            // Checkpoint WAL to ensure all data is in main db file
            await dbContext.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(TRUNCATE);", cancellationToken);
            
            // Copy the database file
            _logger.LogInformation("Creating backup of audit database...");
            File.Copy(dbPath, tempBackupPath, overwrite: true);
            
            // Step 3: Compress the backup
            _logger.LogInformation("Compressing backup...");
            await CompressFileAsync(tempBackupPath, compressedPath, cancellationToken);
            
            // Delete uncompressed temp file
            File.Delete(tempBackupPath);
            
            // Step 4: Upload to R2
            var r2Key = $"audit-archives/audit-{archiveDate:yyyyMM}.db.gz";
            _logger.LogInformation("Uploading archive to R2 at {Key}...", r2Key);
            
            await using (var fileStream = new FileStream(compressedPath, FileMode.Open, FileAccess.Read))
            {
                await r2Storage.UploadFileAsync(r2Key, fileStream, "application/gzip");
            }
            
            _logger.LogInformation("Successfully uploaded audit archive to R2");
            
            // Step 5: Delete compressed temp file
            File.Delete(compressedPath);
            
            // Step 5b: Manage archive retention (keep only last N archives)
            await ManageArchiveRetentionAsync(r2Storage, cancellationToken);
            
            // Step 6: Remove old records from live database (only after successful R2 upload)
            _logger.LogInformation("Removing old records from live database...");
            
            var deletedAuditLogs = await dbContext.AuditLogs
                .Where(x => x.Timestamp < cutoffDate)
                .ExecuteDeleteAsync(cancellationToken);
                
            var deletedLoginAudits = await dbContext.LoginAudits
                .Where(x => x.Timestamp < cutoffDate)
                .ExecuteDeleteAsync(cancellationToken);
            
            _logger.LogInformation("Deleted {AuditLogs} audit logs and {LoginAudits} login audits", 
                deletedAuditLogs, deletedLoginAudits);
            
            // Step 7: VACUUM to reclaim disk space
            _logger.LogInformation("Running VACUUM to reclaim disk space...");
            await dbContext.Database.ExecuteSqlRawAsync("VACUUM;", cancellationToken);
            
            _logger.LogInformation("Audit archival completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Audit archival failed - no records were deleted from live database");
            
            // Cleanup temp files on failure
            if (File.Exists(tempBackupPath))
                File.Delete(tempBackupPath);
            if (File.Exists(compressedPath))
                File.Delete(compressedPath);
                
            throw;
        }
    }

    private static string? ExtractDbPath(string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return null;
            
        // Parse "Data Source=audit.db" or "Data Source=./audit.db"
        var parts = connectionString.Split(';');
        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFullPath(trimmed["Data Source=".Length..]);
            }
        }
        
        return null;
    }

    private static async Task CompressFileAsync(string sourcePath, string destPath, CancellationToken cancellationToken)
    {
        await using var sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read);
        await using var destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write);
        await using var gzipStream = new GZipStream(destStream, CompressionLevel.Optimal);
        
        await sourceStream.CopyToAsync(gzipStream, cancellationToken);
    }
    
    private async Task ManageArchiveRetentionAsync(IR2StorageService r2Storage, CancellationToken cancellationToken)
    {
        try
        {
            const string archivePrefix = "audit-archives/";
            
            // List all archive files
            var archives = await r2Storage.ListFilesAsync(archivePrefix);
            
            if (archives.Count <= _settings.MaxArchiveFiles)
            {
                _logger.LogDebug("Archive count ({Count}) within limit ({Max})", archives.Count, _settings.MaxArchiveFiles);
                return;
            }
            
            // Sort by key (which includes yyyyMM, so alphabetical = chronological)
            var sortedArchives = archives
                .OrderBy(key => key)
                .ToList();
            
            // Delete oldest archives to maintain limit
            var archivesToDelete = sortedArchives
                .Take(sortedArchives.Count - _settings.MaxArchiveFiles)
                .ToList();
            
            foreach (var archiveKey in archivesToDelete)
            {
                try
                {
                    await r2Storage.DeleteFileAsync(archiveKey);
                    _logger.LogInformation("Deleted old archive: {Key}", archiveKey);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete old archive: {Key}", archiveKey);
                }
            }
            
            _logger.LogInformation("Archive retention cleanup complete - deleted {Count} old archives", archivesToDelete.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to manage archive retention - archives may accumulate");
        }
    }
}
