using System.IO.Compression;
using Microsoft.Data.Sqlite;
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
        private readonly IWebHostEnvironment _environment;
        
        // Keep 30 backups = 5 days of history at 4-hour intervals
        private const int BackupRetentionCount = 30;
        private const int KeysRetentionCount = 5; // Keys don't change often, keep fewer

        public DatabaseBackupService(
            ILogger<DatabaseBackupService> logger,
            IOptions<CloudflareR2Settings> r2Settings,
            IConfiguration configuration,
            IR2StorageService r2StorageService,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _r2Settings = r2Settings.Value;
            _configuration = configuration;
            _r2StorageService = r2StorageService;
            _environment = environment;
        }

        public async Task RunOnceAsync()
        {
            await BackupDatabaseToCloudflareR2();
            await BackupAuditDatabaseToCloudflareR2();
            await BackupDataProtectionKeysToCloudflareR2();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Run initial backup on startup (after a short delay to let app fully initialize)
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            
            if (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Running initial backup on startup...");
                    await RunOnceAsync();
                    _logger.LogInformation("Initial backup completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during initial backup on startup.");
                }
            }
            
            while (!stoppingToken.IsCancellationRequested)
            {
                // Wait for next scheduled backup
                await Task.Delay(TimeSpan.FromHours(4), stoppingToken);
                
                if (stoppingToken.IsCancellationRequested)
                    break;
                
                try
                {
                    _logger.LogInformation("Starting scheduled database backup...");
                    await BackupDatabaseToCloudflareR2();
                    _logger.LogInformation("Database backup completed successfully.");
                    
                    _logger.LogInformation("Starting audit database backup...");
                    await BackupAuditDatabaseToCloudflareR2();
                    _logger.LogInformation("Audit database backup completed successfully.");
                    
                    _logger.LogInformation("Starting Data Protection keys backup...");
                    await BackupDataProtectionKeysToCloudflareR2();
                    _logger.LogInformation("Data Protection keys backup completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during scheduled backup.");
                }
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
                // Checkpoint WAL to flush all transactions to main database file
                // This ensures the backup contains all committed data
                await CheckpointWalAsync(connectionString);
                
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

                // Manage backups (keep BackupRetentionCount = 5 days at 4-hour intervals)
                await _r2StorageService.ManageBackupsAsync(_r2Settings.BackupPrefix!, BackupRetentionCount);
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
                // Checkpoint WAL to flush all transactions to main database file
                await CheckpointWalAsync(connectionString);
                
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

                // Manage audit backups (keep BackupRetentionCount = 5 days at 4-hour intervals)
                await _r2StorageService.ManageBackupsAsync(auditBackupPrefix, BackupRetentionCount);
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

        private async Task BackupDataProtectionKeysToCloudflareR2()
        {
            var keysPath = Path.Combine(_environment.ContentRootPath, "keys");
            var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
            
            if (isDocker)
            {
                keysPath = "/app/keys";
            }
            
            if (!Directory.Exists(keysPath))
            {
                _logger.LogWarning("Data Protection keys directory does not exist at {Path} - skipping backup.", keysPath);
                return;
            }
            
            var keyFiles = Directory.GetFiles(keysPath, "*.xml");
            if (keyFiles.Length == 0)
            {
                _logger.LogWarning("No Data Protection key files found - skipping backup.");
                return;
            }
            
            var backupFileName = $"keys-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}.zip";
            var tempBackupPath = Path.Combine(Path.GetTempPath(), backupFileName);
            var keysBackupPrefix = $"{_r2Settings.BackupPrefix}-keys";
            
            try
            {
                // Create a zip archive of all key files
                using (var zipStream = new FileStream(tempBackupPath, FileMode.Create))
                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                {
                    foreach (var keyFile in keyFiles)
                    {
                        var entryName = Path.GetFileName(keyFile);
                        archive.CreateEntryFromFile(keyFile, entryName, CompressionLevel.Optimal);
                    }
                }
                
                // Upload the backup
                var uploadResult = await _r2StorageService.UploadFileAsync(
                    backupFileName,
                    tempBackupPath,
                    keysBackupPrefix);
                    
                _logger.LogInformation("Data Protection keys backed up with key {Key} to Cloudflare R2. ({Count} key files)", 
                    uploadResult.Key, keyFiles.Length);
                    
                // Manage keys backups (keep fewer since keys don't change often)
                await _r2StorageService.ManageBackupsAsync(keysBackupPrefix, KeysRetentionCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Data Protection keys backup");
                // Don't throw - keys backup failure shouldn't stop other backups
            }
            finally
            {
                try
                {
                    if (File.Exists(tempBackupPath))
                    {
                        File.Delete(tempBackupPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temporary keys backup file");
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
        
        /// <summary>
        /// Checkpoint WAL mode to flush all transactions to the main database file.
        /// TRUNCATE mode resets the WAL file to zero bytes after checkpoint.
        /// This ensures the .db file contains all committed data for a clean backup.
        /// </summary>
        private async Task CheckpointWalAsync(string connectionString)
        {
            try
            {
                await using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();
                
                await using var command = connection.CreateCommand();
                command.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
                await command.ExecuteNonQueryAsync();
                
                _logger.LogDebug("WAL checkpoint completed successfully.");
            }
            catch (Exception ex)
            {
                // Log but don't fail - backup can still proceed, it just might miss recent transactions
                _logger.LogWarning(ex, "WAL checkpoint failed. Backup will proceed but may not include very recent transactions.");
            }
        }
    }
}
