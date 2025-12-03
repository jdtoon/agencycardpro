using AgencyCardPro.Infrastructure;
using AgencyCardPro.Services.Backup;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Swap.Htmx;
using System.IO.Compression;

namespace AgencyCardPro.Modules.Settings.Controllers;

/// <summary>
/// Admin-only controller for backup management and disaster recovery operations.
/// Provides ability to view backups, trigger manual backups, and restore from R2.
/// </summary>
[Authorize]
[RequirePermission("IsAdmin")]
public class BackupController : SwapController
{
    private readonly ILogger<BackupController> _logger;
    private readonly IR2StorageService _r2StorageService;
    private readonly CloudflareR2Settings _r2Settings;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly IServiceProvider _serviceProvider;

    public BackupController(
        ILogger<BackupController> logger,
        IR2StorageService r2StorageService,
        IOptions<CloudflareR2Settings> r2Settings,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _r2StorageService = r2StorageService;
        _r2Settings = r2Settings.Value;
        _configuration = configuration;
        _environment = environment;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// List all available backups in R2 storage.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new BackupStatusModel();

        if (!_r2StorageService.IsConfigured)
        {
            model.IsConfigured = false;
            model.ErrorMessage = "R2 storage is not configured. Backups are disabled in local development.";
            return SwapView(model);
        }

        try
        {
            // List main database backups
            var mainBackups = await _r2StorageService.ListFilesAsync(_r2Settings.BackupPrefix!);
            model.MainDatabaseBackups = mainBackups
                .Where(k => !k.Contains("-audit") && !k.Contains("-keys") && !k.Contains("audit-archives"))
                .Select(k => new BackupFileInfo { Key = k, Name = Path.GetFileName(k) })
                .OrderByDescending(b => b.Name)
                .ToList();

            // List audit database backups
            var auditPrefix = $"{_r2Settings.BackupPrefix}-audit";
            var auditBackups = await _r2StorageService.ListFilesAsync(auditPrefix);
            model.AuditDatabaseBackups = auditBackups
                .Select(k => new BackupFileInfo { Key = k, Name = Path.GetFileName(k) })
                .OrderByDescending(b => b.Name)
                .ToList();

            // List Data Protection keys backups
            var keysPrefix = $"{_r2Settings.BackupPrefix}-keys";
            var keysBackups = await _r2StorageService.ListFilesAsync(keysPrefix);
            model.KeysBackups = keysBackups
                .Select(k => new BackupFileInfo { Key = k, Name = Path.GetFileName(k) })
                .OrderByDescending(b => b.Name)
                .ToList();

            // List audit archives
            var archivesPrefix = "audit-archives";
            var archives = await _r2StorageService.ListFilesAsync(archivesPrefix);
            model.AuditArchives = archives
                .Select(k => new BackupFileInfo { Key = k, Name = Path.GetFileName(k) })
                .OrderByDescending(b => b.Name)
                .ToList();

            model.IsConfigured = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing backups from R2");
            model.IsConfigured = false;
            model.ErrorMessage = "Failed to connect to R2 storage. Check configuration.";
        }

        return SwapView(model);
    }

    /// <summary>
    /// Trigger an immediate backup of all databases and keys.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> TriggerBackup()
    {
        try
        {
            var backupService = _serviceProvider.GetRequiredService<DatabaseBackupService>();
            await backupService.RunOnceAsync();

            return SwapResponse()
                .WithSuccessToast("Backup completed successfully. Refresh the page to see new backups.")
                .Build();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error triggering manual backup");
            return SwapResponse()
                .WithErrorToast($"Backup failed: {ex.Message}")
                .Build();
        }
    }

    /// <summary>
    /// Download a backup file from R2 for manual inspection.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Download(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return BadRequest("Key is required");
        }

        try
        {
            var stream = await _r2StorageService.DownloadFileAsync(key);
            var fileName = Path.GetFileName(key);
            return File(stream, "application/octet-stream", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading backup {Key}", key);
            return SwapResponse()
                .WithErrorToast($"Download failed: {ex.Message}")
                .Build();
        }
    }

    /// <summary>
    /// Restore the main database from a backup.
    /// WARNING: This will overwrite the current database!
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RestoreMainDatabase(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return SwapResponse().WithErrorToast("Backup key is required").Build();
        }

        try
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            var dbPath = ExtractDatabaseFilePath(connectionString!);

            // Download backup
            using var backupStream = await _r2StorageService.DownloadFileAsync(key);

            // Create a pre-restore backup
            var preRestorePath = $"{dbPath}.pre-restore-{DateTime.UtcNow:yyyyMMddHHmmss}";
            if (System.IO.File.Exists(dbPath))
            {
                System.IO.File.Copy(dbPath, preRestorePath);
            }

            // Write the restored database
            using (var fileStream = new FileStream(dbPath, FileMode.Create, FileAccess.Write))
            {
                await backupStream.CopyToAsync(fileStream);
            }

            _logger.LogWarning("Main database restored from backup {Key}. Pre-restore backup saved to {PreRestore}", 
                key, preRestorePath);

            return SwapResponse()
                .WithSuccessToast("Database restored successfully. Restart the application to apply changes.")
                .Build();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring main database from {Key}", key);
            return SwapResponse()
                .WithErrorToast($"Restore failed: {ex.Message}")
                .Build();
        }
    }

    /// <summary>
    /// Restore the audit database from a backup.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RestoreAuditDatabase(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return SwapResponse().WithErrorToast("Backup key is required").Build();
        }

        try
        {
            var connectionString = _configuration.GetConnectionString("AuditConnection");
            var dbPath = ExtractDatabaseFilePath(connectionString!);

            // Download backup
            using var backupStream = await _r2StorageService.DownloadFileAsync(key);

            // Create a pre-restore backup
            var preRestorePath = $"{dbPath}.pre-restore-{DateTime.UtcNow:yyyyMMddHHmmss}";
            if (System.IO.File.Exists(dbPath))
            {
                System.IO.File.Copy(dbPath, preRestorePath);
            }

            // Write the restored database
            using (var fileStream = new FileStream(dbPath, FileMode.Create, FileAccess.Write))
            {
                await backupStream.CopyToAsync(fileStream);
            }

            _logger.LogWarning("Audit database restored from backup {Key}. Pre-restore backup saved to {PreRestore}", 
                key, preRestorePath);

            return SwapResponse()
                .WithSuccessToast("Audit database restored successfully.")
                .Build();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring audit database from {Key}", key);
            return SwapResponse()
                .WithErrorToast($"Restore failed: {ex.Message}")
                .Build();
        }
    }

    /// <summary>
    /// Restore Data Protection keys from a backup.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RestoreKeys(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return SwapResponse().WithErrorToast("Backup key is required").Build();
        }

        try
        {
            var keysPath = Path.Combine(_environment.ContentRootPath, "keys");
            var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
            
            if (isDocker)
            {
                keysPath = "/app/keys";
            }

            // Download the keys backup
            using var backupStream = await _r2StorageService.DownloadFileAsync(key);

            // Extract to keys directory
            using var archive = new ZipArchive(backupStream, ZipArchiveMode.Read);
            
            // Ensure directory exists
            if (!Directory.Exists(keysPath))
            {
                Directory.CreateDirectory(keysPath);
            }

            foreach (var entry in archive.Entries)
            {
                var targetPath = Path.Combine(keysPath, entry.Name);
                entry.ExtractToFile(targetPath, overwrite: true);
            }

            _logger.LogWarning("Data Protection keys restored from backup {Key}. Restart the application to apply.", key);

            return SwapResponse()
                .WithSuccessToast($"Restored {archive.Entries.Count} key files. Restart the application to apply.")
                .Build();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring keys from {Key}", key);
            return SwapResponse()
                .WithErrorToast($"Restore failed: {ex.Message}")
                .Build();
        }
    }

    /// <summary>
    /// Get backup health status for monitoring.
    /// </summary>
    [HttpGet]
    [AllowAnonymous] // Allow health checks without auth
    public async Task<IActionResult> Health()
    {
        try
        {
            var mainBackups = await _r2StorageService.ListFilesAsync(_r2Settings.BackupPrefix!);
            var latestMain = mainBackups
                .Where(k => !k.Contains("-audit") && !k.Contains("-keys"))
                .OrderByDescending(k => k)
                .FirstOrDefault();

            var keysPrefix = $"{_r2Settings.BackupPrefix}-keys";
            var keysBackups = await _r2StorageService.ListFilesAsync(keysPrefix);
            var latestKeys = keysBackups.OrderByDescending(k => k).FirstOrDefault();

            var status = new
            {
                healthy = latestMain != null,
                lastMainBackup = latestMain != null ? ExtractTimestampFromKey(latestMain) : null,
                lastKeysBackup = latestKeys != null ? ExtractTimestampFromKey(latestKeys) : null,
                mainBackupCount = mainBackups.Count(k => !k.Contains("-audit") && !k.Contains("-keys")),
                keysBackupCount = keysBackups.Count,
                timestamp = DateTime.UtcNow
            };

            return Json(status);
        }
        catch (Exception ex)
        {
            return Json(new { healthy = false, error = ex.Message, timestamp = DateTime.UtcNow });
        }
    }

    private static string ExtractDatabaseFilePath(string connectionString)
    {
        var match = System.Text.RegularExpressions.Regex.Match(connectionString, @"Data Source=([^;]+)");
        return match.Success ? match.Groups[1].Value : throw new InvalidOperationException("Invalid connection string");
    }

    private static string? ExtractTimestampFromKey(string key)
    {
        // Keys look like: backups/agencycardpro/20241202120000_backup-2024-12-02-12-00-00.db
        var fileName = Path.GetFileName(key);
        // Extract the timestamp portion
        var match = System.Text.RegularExpressions.Regex.Match(fileName, @"(\d{4}-\d{2}-\d{2}-\d{2}-\d{2}-\d{2})");
        return match.Success ? match.Groups[1].Value : fileName;
    }
}

public class BackupStatusModel
{
    public bool IsConfigured { get; set; }
    public string? ErrorMessage { get; set; }
    public List<BackupFileInfo> MainDatabaseBackups { get; set; } = new();
    public List<BackupFileInfo> AuditDatabaseBackups { get; set; } = new();
    public List<BackupFileInfo> KeysBackups { get; set; } = new();
    public List<BackupFileInfo> AuditArchives { get; set; } = new();
}

public class BackupFileInfo
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
}
