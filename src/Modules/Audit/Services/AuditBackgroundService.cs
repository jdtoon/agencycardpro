using AgencyCardPro.Modules.Audit.Data;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// Background service that periodically writes queued audit entries to the database.
/// Runs on a timer to batch writes and avoid blocking request threads.
/// </summary>
public class AuditBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AuditService _auditService;
    private readonly ILogger<AuditBackgroundService> _logger;
    private readonly TimeSpan _flushInterval = TimeSpan.FromSeconds(5);
    private const int BatchSize = 100;

    public AuditBackgroundService(
        IServiceProvider serviceProvider,
        IAuditService auditService,
        ILogger<AuditBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _auditService = (AuditService)auditService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Audit background service started");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await FlushQueuesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error flushing audit queues");
            }
            
            await Task.Delay(_flushInterval, stoppingToken);
        }
        
        // Final flush on shutdown
        try
        {
            await FlushQueuesAsync(CancellationToken.None);
            _logger.LogInformation("Audit background service stopped - final flush complete");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during final audit flush");
        }
    }

    private async Task FlushQueuesAsync(CancellationToken cancellationToken)
    {
        var auditLogsWritten = 0;
        var loginAuditsWritten = 0;
        
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
        
        // Process audit logs
        var auditBatch = new List<Entities.AuditLog>(BatchSize);
        while (auditBatch.Count < BatchSize && _auditService.AuditLogQueue.TryDequeue(out var entry))
        {
            auditBatch.Add(entry);
        }
        
        if (auditBatch.Count > 0)
        {
            dbContext.AuditLogs.AddRange(auditBatch);
            auditLogsWritten = auditBatch.Count;
        }
        
        // Process login audits
        var loginBatch = new List<Entities.LoginAudit>(BatchSize);
        while (loginBatch.Count < BatchSize && _auditService.LoginAuditQueue.TryDequeue(out var entry))
        {
            loginBatch.Add(entry);
        }
        
        if (loginBatch.Count > 0)
        {
            dbContext.LoginAudits.AddRange(loginBatch);
            loginAuditsWritten = loginBatch.Count;
        }
        
        // Save if we have entries
        if (auditLogsWritten > 0 || loginAuditsWritten > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogDebug("Flushed {AuditLogs} audit logs and {LoginAudits} login audits", 
                auditLogsWritten, loginAuditsWritten);
        }
    }
}
