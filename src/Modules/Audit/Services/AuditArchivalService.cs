using System.IO.Compression;
using System.Text.Json;
using AgencyCardPro.Modules.Audit.Data;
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
    /// Number of days to retain audit logs before archival.
    /// Default: 90 days.
    /// </summary>
    public int RetentionDays { get; set; } = 90;
    
    /// <summary>
    /// Path where archived audit files will be stored.
    /// Default: ./audit-archive
    /// </summary>
    public string ArchivePath { get; set; } = "./audit-archive";
    
    /// <summary>
    /// Hour of the day (0-23) when archival runs.
    /// Default: 2 (2 AM).
    /// </summary>
    public int ArchiveHour { get; set; } = 2;
    
    /// <summary>
    /// Whether archival is enabled.
    /// Default: true.
    /// </summary>
    public bool ArchiveEnabled { get; set; } = true;
}

/// <summary>
/// Background service that archives old audit logs to JSON files.
/// Runs daily at the configured hour.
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
        if (!_settings.ArchiveEnabled)
        {
            _logger.LogInformation("Audit archival is disabled");
            return;
        }
        
        _logger.LogInformation("Audit archival service started - runs daily at {Hour}:00", _settings.ArchiveHour);
        
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var nextRun = GetNextRunTime(now);
            var delay = nextRun - now;
            
            _logger.LogDebug("Next audit archival scheduled for {NextRun}", nextRun);
            
            await Task.Delay(delay, stoppingToken);
            
            if (stoppingToken.IsCancellationRequested)
                break;
                
            try
            {
                await ArchiveOldLogsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during audit archival");
            }
        }
    }

    private DateTime GetNextRunTime(DateTime now)
    {
        var today = now.Date.AddHours(_settings.ArchiveHour);
        
        if (now < today)
            return today;
            
        return today.AddDays(1);
    }

    private async Task ArchiveOldLogsAsync(CancellationToken cancellationToken)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-_settings.RetentionDays);
        
        _logger.LogInformation("Starting audit archival for logs older than {CutoffDate}", cutoffDate);
        
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
        
        // Get logs to archive
        var logsToArchive = await dbContext.AuditLogs
            .Where(x => x.Timestamp < cutoffDate)
            .OrderBy(x => x.Timestamp)
            .ToListAsync(cancellationToken);
            
        var loginLogsToArchive = await dbContext.LoginAudits
            .Where(x => x.Timestamp < cutoffDate)
            .OrderBy(x => x.Timestamp)
            .ToListAsync(cancellationToken);
            
        if (logsToArchive.Count == 0 && loginLogsToArchive.Count == 0)
        {
            _logger.LogInformation("No logs to archive");
            return;
        }
        
        // Ensure archive directory exists
        var archivePath = Path.GetFullPath(_settings.ArchivePath);
        Directory.CreateDirectory(archivePath);
        
        // Group logs by date and write files
        var auditLogsByDate = logsToArchive.GroupBy(x => x.Timestamp.Date);
        foreach (var group in auditLogsByDate)
        {
            var fileName = $"audit-{group.Key:yyyy-MM-dd}.json.gz";
            var filePath = Path.Combine(archivePath, fileName);
            
            await WriteCompressedJsonAsync(filePath, group.ToList(), cancellationToken);
            _logger.LogInformation("Archived {Count} audit logs to {File}", group.Count(), fileName);
        }
        
        var loginLogsByDate = loginLogsToArchive.GroupBy(x => x.Timestamp.Date);
        foreach (var group in loginLogsByDate)
        {
            var fileName = $"login-audit-{group.Key:yyyy-MM-dd}.json.gz";
            var filePath = Path.Combine(archivePath, fileName);
            
            await WriteCompressedJsonAsync(filePath, group.ToList(), cancellationToken);
            _logger.LogInformation("Archived {Count} login audits to {File}", group.Count(), fileName);
        }
        
        // Delete archived logs from database
        dbContext.AuditLogs.RemoveRange(logsToArchive);
        dbContext.LoginAudits.RemoveRange(loginLogsToArchive);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Archival complete - removed {AuditLogs} audit logs and {LoginAudits} login audits from database",
            logsToArchive.Count, loginLogsToArchive.Count);
    }

    private static async Task WriteCompressedJsonAsync<T>(string filePath, T data, CancellationToken cancellationToken)
    {
        await using var fileStream = new FileStream(filePath, FileMode.Create);
        await using var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal);
        
        var options = new JsonSerializerOptions 
        { 
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        await JsonSerializer.SerializeAsync(gzipStream, data, options, cancellationToken);
    }
}
