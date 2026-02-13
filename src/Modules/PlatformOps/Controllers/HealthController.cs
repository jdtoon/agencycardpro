using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Audit.Data;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Settings;
using System.Text.RegularExpressions;

namespace AgencyCardPro.Modules.PlatformOps.Controllers;

/// <summary>
/// Health check endpoint for monitoring backup status and system health.
/// Returns JSON suitable for monitoring tools (uptime robots, Kubernetes probes, etc.)
/// </summary>
[Route("api/health")]
[ApiController]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;
    private readonly AppDbContext _dbContext;
    private readonly AuditDbContext _auditDbContext;
    private readonly IR2StorageService _r2StorageService;
    private readonly CloudflareR2Settings _r2Settings;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public HealthController(
        ILogger<HealthController> logger,
        AppDbContext dbContext,
        AuditDbContext auditDbContext,
        IR2StorageService r2StorageService,
        IOptions<CloudflareR2Settings> r2Settings,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _dbContext = dbContext;
        _auditDbContext = auditDbContext;
        _r2StorageService = r2StorageService;
        _r2Settings = r2Settings.Value;
        _configuration = configuration;
        _environment = environment;
    }

    /// <summary>
    /// Basic health check - returns 200 if app is running
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    /// <summary>
    /// Detailed health check with database and backup status
    /// </summary>
    [HttpGet("detailed")]
    public async Task<IActionResult> GetDetailed()
    {
        var version = GetType().Assembly.GetName().Version?.ToString() ?? "1.0.0";
        var health = new DetailedHealthResponse
        {
            Timestamp = DateTime.UtcNow,
            Environment = _environment.EnvironmentName,
            Version = version
        };

        // Check main database
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync();
            health.MainDatabase = new DatabaseHealth
            {
                Status = canConnect ? "healthy" : "unhealthy",
                CanConnect = canConnect
            };
            
            var mainDbPath = ExtractDatabaseFilePath(_configuration.GetConnectionString("DefaultConnection"));
            if (!string.IsNullOrEmpty(mainDbPath) && System.IO.File.Exists(mainDbPath))
            {
                var fileInfo = new FileInfo(mainDbPath);
                health.MainDatabase.SizeBytes = fileInfo.Length;
                health.MainDatabase.LastModified = fileInfo.LastWriteTimeUtc;
            }
        }
        catch (Exception ex)
        {
            health.MainDatabase = new DatabaseHealth { Status = "error", Error = ex.Message };
        }

        // Check audit database
        try
        {
            var canConnect = await _auditDbContext.Database.CanConnectAsync();
            health.AuditDatabase = new DatabaseHealth
            {
                Status = canConnect ? "healthy" : "unhealthy",
                CanConnect = canConnect
            };
            
            var auditDbPath = ExtractDatabaseFilePath(_configuration.GetConnectionString("AuditConnection"));
            if (!string.IsNullOrEmpty(auditDbPath) && System.IO.File.Exists(auditDbPath))
            {
                var fileInfo = new FileInfo(auditDbPath);
                health.AuditDatabase.SizeBytes = fileInfo.Length;
                health.AuditDatabase.LastModified = fileInfo.LastWriteTimeUtc;
            }
        }
        catch (Exception ex)
        {
            health.AuditDatabase = new DatabaseHealth { Status = "error", Error = ex.Message };
        }

        // Check R2 connectivity and backup status
        health.Backups = await CheckBackupStatusAsync();

        // Overall status
        health.Status = DetermineOverallStatus(health);

        return Ok(health);
    }

    /// <summary>
    /// Backup status only - useful for monitoring dashboards
    /// </summary>
    [HttpGet("backups")]
    public async Task<IActionResult> GetBackupStatus()
    {
        var status = await CheckBackupStatusAsync();
        return Ok(status);
    }

    private async Task<BackupHealth> CheckBackupStatusAsync()
    {
        var backup = new BackupHealth();

        // Check if R2 is configured
        backup.R2Configured = _r2StorageService.IsConfigured;

        if (!backup.R2Configured)
        {
            backup.Status = "unconfigured";
            return backup;
        }

        try
        {
            // List main database backups
            var mainBackups = await _r2StorageService.ListFilesAsync(_r2Settings.BackupPrefix ?? "backups/agencycardpro");
            backup.MainDatabaseBackupCount = mainBackups.Count(k => k.EndsWith(".db"));
            backup.LastMainDatabaseBackup = ParseLatestBackupTime(mainBackups.Where(k => k.EndsWith(".db")));

            // List audit database backups
            var auditBackups = await _r2StorageService.ListFilesAsync($"{_r2Settings.BackupPrefix}-audit");
            backup.AuditDatabaseBackupCount = auditBackups.Count(k => k.EndsWith(".db"));
            backup.LastAuditDatabaseBackup = ParseLatestBackupTime(auditBackups.Where(k => k.EndsWith(".db")));

            // List keys backups
            var keysBackups = await _r2StorageService.ListFilesAsync($"{_r2Settings.BackupPrefix}-keys");
            backup.KeysBackupCount = keysBackups.Count(k => k.EndsWith(".zip"));
            backup.LastKeysBackup = ParseLatestBackupTime(keysBackups.Where(k => k.EndsWith(".zip")));

            // Determine backup health
            var lastBackup = new[] { backup.LastMainDatabaseBackup, backup.LastAuditDatabaseBackup }
                .Where(d => d.HasValue)
                .DefaultIfEmpty(null)
                .Max();

            if (!lastBackup.HasValue)
            {
                backup.Status = "no_backups";
            }
            else if (lastBackup.Value < DateTime.UtcNow.AddHours(-8)) // More than 2 cycles missed
            {
                backup.Status = "stale";
            }
            else
            {
                backup.Status = "healthy";
            }
        }
        catch (Exception ex)
        {
            backup.Status = "error";
            backup.Error = ex.Message;
        }

        return backup;
    }

    private static string? ExtractDatabaseFilePath(string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return null;

        var match = Regex.Match(connectionString, @"Data Source=([^;]+)", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static DateTime? ParseLatestBackupTime(IEnumerable<string> backupKeys)
    {
        // Backup filenames contain timestamp: backup-2025-12-02-12-00-00.db
        DateTime? latest = null;
        
        foreach (var key in backupKeys)
        {
            var fileName = Path.GetFileNameWithoutExtension(key);
            // Try to extract date from filename pattern: *-yyyy-MM-dd-HH-mm-ss
            var match = Regex.Match(fileName, @"(\d{4}-\d{2}-\d{2}-\d{2}-\d{2}-\d{2})");
            if (match.Success && DateTime.TryParseExact(match.Groups[1].Value, "yyyy-MM-dd-HH-mm-ss", 
                System.Globalization.CultureInfo.InvariantCulture, 
                System.Globalization.DateTimeStyles.AssumeUniversal, out var parsed))
            {
                if (!latest.HasValue || parsed > latest.Value)
                {
                    latest = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                }
            }
        }
        
        return latest;
    }

    private static string DetermineOverallStatus(DetailedHealthResponse health)
    {
        if (health.MainDatabase?.Status != "healthy")
            return "unhealthy";
        
        if (health.Backups?.Status == "error" || health.Backups?.Status == "stale")
            return "degraded";
        
        if (health.Backups?.Status == "unconfigured" || health.Backups?.Status == "no_backups")
            return "warning";
        
        return "healthy";
    }

    /// <summary>
    /// Usage statistics for monitoring by AppHiveHub.
    /// </summary>
    [HttpGet("usage")]
    public async Task<IActionResult> GetUsage()
    {
        var userCount = await _dbContext.Users.CountAsync();
        var clientCount = await _dbContext.Clients.CountAsync();
        var quoteCount = await _dbContext.Quotes.CountAsync();
        
        // Get database size in GB
        var mainDbPath = ExtractDatabaseFilePath(_configuration.GetConnectionString("DefaultConnection"));
        decimal storageUsedGb = 0;
        if (!string.IsNullOrEmpty(mainDbPath) && System.IO.File.Exists(mainDbPath))
        {
            var fileInfo = new FileInfo(mainDbPath);
            storageUsedGb = Math.Round((decimal)fileInfo.Length / (1024 * 1024 * 1024), 2);
        }
        
        return Ok(new 
        {
            timestamp = DateTime.UtcNow,
            users = new { current = userCount },
            storage = new { currentGb = storageUsedGb },
            entities = new
            {
                clients = clientCount,
                quotes = quoteCount
            }
        });
    }
}

#region Response DTOs

public class DetailedHealthResponse
{
    public string Status { get; set; } = "unknown";
    public DateTime Timestamp { get; set; }
    public string Environment { get; set; } = "";
    public string? Version { get; set; }
    public DatabaseHealth? MainDatabase { get; set; }
    public DatabaseHealth? AuditDatabase { get; set; }
    public BackupHealth? Backups { get; set; }
}

public class DatabaseHealth
{
    public string Status { get; set; } = "unknown";
    public bool CanConnect { get; set; }
    public long? SizeBytes { get; set; }
    public DateTime? LastModified { get; set; }
    public string? Error { get; set; }
}

public class BackupHealth
{
    public string Status { get; set; } = "unknown";
    public bool R2Configured { get; set; }
    public int MainDatabaseBackupCount { get; set; }
    public DateTime? LastMainDatabaseBackup { get; set; }
    public int AuditDatabaseBackupCount { get; set; }
    public DateTime? LastAuditDatabaseBackup { get; set; }
    public int KeysBackupCount { get; set; }
    public DateTime? LastKeysBackup { get; set; }
    public string? Error { get; set; }
}

#endregion
