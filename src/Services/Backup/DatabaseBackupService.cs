using Microsoft.Extensions.Options;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Settings;

namespace AgencyCardPro.Services.Backup
{
    public class DatabaseBackupService : BackgroundService
    {
        private readonly ILogger<DatabaseBackupService> _logger;
        private readonly CloudflareR2Settings _r2Settings;
        private readonly IConfiguration _configuration;
        private readonly IR2StorageService _r2StorageService;

        public DatabaseBackupService(
            ILogger<DatabaseBackupService> logger,
            IOptions<CloudflareR2Settings> r2Settings,
            IConfiguration configuration,
            IR2StorageService r2StorageService)
        {
            _logger = logger;
            _r2Settings = r2Settings.Value;
            _configuration = configuration;
            _r2StorageService = r2StorageService;
        }

        public async Task RunOnceAsync()
        {
            await BackupDatabaseToCloudflareR2();
            await BackupAuditDatabaseToCloudflareR2();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Starting database backup...");
                    await BackupDatabaseToCloudflareR2();
                    _logger.LogInformation("Database backup completed successfully.");
                    
                    _logger.LogInformation("Starting audit database backup...");
                    await BackupAuditDatabaseToCloudflareR2();
                    _logger.LogInformation("Audit database backup completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during database backup.");
                }

                await Task.Delay(TimeSpan.FromHours(4), stoppingToken);
            }
        }

        private async Task BackupDatabaseToCloudflareR2()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                _logger.LogError("Connection string 'DefaultConnection' is missing.");
                return;
            }

            var databaseFilePath = ExtractDatabaseFilePath(connectionString);

            var backupFileName = $"backup-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}.db";
            var tempBackupPath = Path.Combine(Path.GetTempPath(), backupFileName);

            try
            {
                // Create a copy of the database
                File.Copy(databaseFilePath, tempBackupPath, overwrite: true);

                // Ensure the file exists and is accessible
                if (!File.Exists(tempBackupPath))
                {
                    throw new FileNotFoundException("Backup file was not created successfully", tempBackupPath);
                }

                // Upload the backup
                var uploadResult = await _r2StorageService.UploadFileAsync(
                    backupFileName,
                    tempBackupPath,
                    _r2Settings.BackupPrefix);

                _logger.LogInformation($"Database backed up with key {uploadResult.Key} to Cloudflare R2.");

                // Manage backups (keep only 5)
                await _r2StorageService.ManageBackupsAsync(_r2Settings.BackupPrefix!, 5);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during backup process");
                throw;
            }
            finally
            {
                // Clean up the temporary file
                try
                {
                    if (File.Exists(tempBackupPath))
                    {
                        File.Delete(tempBackupPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary backup file");
                }
            }
        }

        private async Task BackupAuditDatabaseToCloudflareR2()
        {
            var connectionString = _configuration.GetConnectionString("AuditConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                _logger.LogWarning("Connection string 'AuditConnection' is missing - skipping audit backup.");
                return;
            }

            var databaseFilePath = ExtractDatabaseFilePath(connectionString);
            
            if (!File.Exists(databaseFilePath))
            {
                _logger.LogWarning("Audit database file does not exist at {Path} - skipping backup.", databaseFilePath);
                return;
            }

            var backupFileName = $"audit-backup-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}.db";
            var tempBackupPath = Path.Combine(Path.GetTempPath(), backupFileName);
            var auditBackupPrefix = $"{_r2Settings.BackupPrefix}-audit";

            try
            {
                // Create a copy of the audit database
                File.Copy(databaseFilePath, tempBackupPath, overwrite: true);

                // Ensure the file exists and is accessible
                if (!File.Exists(tempBackupPath))
                {
                    throw new FileNotFoundException("Audit backup file was not created successfully", tempBackupPath);
                }

                // Upload the backup
                var uploadResult = await _r2StorageService.UploadFileAsync(
                    backupFileName,
                    tempBackupPath,
                    auditBackupPrefix);

                _logger.LogInformation($"Audit database backed up with key {uploadResult.Key} to Cloudflare R2.");

                // Manage audit backups (keep only 5)
                await _r2StorageService.ManageBackupsAsync(auditBackupPrefix, 5);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during audit backup process");
                // Don't throw - audit backup failure shouldn't stop main backup
            }
            finally
            {
                // Clean up the temporary file
                try
                {
                    if (File.Exists(tempBackupPath))
                    {
                        File.Delete(tempBackupPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary audit backup file");
                }
            }
        }

        private string ExtractDatabaseFilePath(string connectionString)
        {
            var match = System.Text.RegularExpressions.Regex.Match(connectionString, @"Data Source=([^;]+)");

            if (match.Success)
            {
                return match.Groups[1].Value;
            }

            throw new InvalidOperationException("Invalid connection string format.");
        }
    }
}
