namespace AgencyCardPro.Modules.PlatformOps.Models;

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