using AgencyCardPro.Modules.Audit.Data;
using AgencyCardPro.Modules.Audit.Entities;
using AgencyCardPro.Modules.Audit.Events;
using AgencyCardPro.Modules.Audit.Services;
using AgencyCardPro.Modules.Audit.Views;
using AgencyCardPro.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Audit.Controllers;

/// <summary>
/// Controller for viewing audit logs and login history.
/// Admin-only access.
/// </summary>
[Authorize]
[RequirePermission(nameof(Auth.Services.IPermissionService.CanViewAuditLogs))]
public class AuditController : SwapController
{
    private readonly AuditDbContext _auditDb;
    
    public AuditController(AuditDbContext auditDb)
    {
        _auditDb = auditDb;
    }
    
    /// <summary>
    /// Main audit log page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var stats = await GetStatsAsync();
        return SwapView(stats);
    }
    
    // ===== AUDIT LOG FILTERS + TABLE (separate partials) =====
    
    /// <summary>
    /// Returns just the filters partial (doesn't reload with table).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Filters()
    {
        var model = new AuditFiltersViewModel
        {
            EntityTypes = await GetEntityTypesAsync()
        };
        return PartialView(AuditViews.Partials.AuditFilters, model);
    }
    
    /// <summary>
    /// Returns just the table partial (reloads on filter change).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Table([FromQuery] AuditFilterDto filter)
    {
        var query = _auditDb.AuditLogs.AsQueryable();
        
        // Apply filters
        if (!string.IsNullOrEmpty(filter.EntityType))
            query = query.Where(x => x.EntityType == filter.EntityType);
            
        if (!string.IsNullOrEmpty(filter.EntityId))
            query = query.Where(x => x.EntityId == filter.EntityId);
            
        if (!string.IsNullOrEmpty(filter.UserId))
            query = query.Where(x => x.UserId == filter.UserId);
            
        if (filter.Action.HasValue)
            query = query.Where(x => x.Action == filter.Action.Value);
            
        if (filter.FromDate.HasValue)
            query = query.Where(x => x.Timestamp >= filter.FromDate.Value);
            
        if (filter.ToDate.HasValue)
            query = query.Where(x => x.Timestamp <= filter.ToDate.Value.AddDays(1));
            
        if (!string.IsNullOrEmpty(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(x => 
                (x.EntityType != null && x.EntityType.ToLower().Contains(search)) ||
                (x.UserName != null && x.UserName.ToLower().Contains(search)) ||
                (x.EntityId != null && x.EntityId.Contains(search)));
        }
        
        // Get total count
        var totalCount = await query.CountAsync();
        
        // Apply pagination
        var logs = await query
            .OrderByDescending(x => x.Timestamp)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new AuditLogDto
            {
                Id = x.Id,
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Action = x.Action,
                OldValues = x.OldValues,
                NewValues = x.NewValues,
                ChangedProperties = x.ChangedProperties,
                UserId = x.UserId,
                UserName = x.UserName,
                IpAddress = x.IpAddress,
                RequestPath = x.RequestPath,
                Timestamp = x.Timestamp
            })
            .ToListAsync();
            
        var model = new AuditTableViewModel
        {
            Logs = logs,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize),
            Page = filter.Page
        };
        
        return PartialView(AuditViews.Partials.AuditTable, model);
    }
    
    // ===== LOGIN AUDIT FILTERS + TABLE (separate partials) =====
    
    /// <summary>
    /// Returns just the login filters partial.
    /// </summary>
    [HttpGet]
    public IActionResult LoginFilters()
    {
        var model = new LoginFiltersViewModel();
        return PartialView(AuditViews.Partials.LoginFilters, model);
    }
    
    /// <summary>
    /// Returns just the login table partial.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> LoginTable([FromQuery] LoginAuditFilterDto filter)
    {
        var query = _auditDb.LoginAudits.AsQueryable();
        
        // Apply filters
        if (!string.IsNullOrEmpty(filter.UserId))
            query = query.Where(x => x.UserId == filter.UserId);
            
        if (filter.Action.HasValue)
            query = query.Where(x => x.Action == filter.Action.Value);
            
        if (filter.Success.HasValue)
            query = query.Where(x => x.Success == filter.Success.Value);
            
        if (filter.FromDate.HasValue)
            query = query.Where(x => x.Timestamp >= filter.FromDate.Value);
            
        if (filter.ToDate.HasValue)
            query = query.Where(x => x.Timestamp <= filter.ToDate.Value.AddDays(1));
            
        if (!string.IsNullOrEmpty(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(x => 
                (x.UserName != null && x.UserName.ToLower().Contains(search)) ||
                (x.IpAddress != null && x.IpAddress.Contains(search)));
        }
        
        // Get total count
        var totalCount = await query.CountAsync();
        
        // Apply pagination
        var logs = await query
            .OrderByDescending(x => x.Timestamp)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new LoginAuditDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.UserName,
                Action = x.Action,
                Success = x.Success,
                FailReason = x.FailReason,
                IpAddress = x.IpAddress,
                TwoFactorUsed = x.TwoFactorUsed,
                Timestamp = x.Timestamp
            })
            .ToListAsync();
            
        var model = new LoginTableViewModel
        {
            Logs = logs,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize),
            Page = filter.Page
        };
        
        return PartialView(AuditViews.Partials.LoginTable, model);
    }
    
    /// <summary>
    /// Returns the detail view for a single audit log entry.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detail(long id)
    {
        var log = await _auditDb.AuditLogs
            .Where(x => x.Id == id)
            .Select(x => new AuditLogDto
            {
                Id = x.Id,
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Action = x.Action,
                OldValues = x.OldValues,
                NewValues = x.NewValues,
                ChangedProperties = x.ChangedProperties,
                UserId = x.UserId,
                UserName = x.UserName,
                IpAddress = x.IpAddress,
                RequestPath = x.RequestPath,
                Timestamp = x.Timestamp
            })
            .FirstOrDefaultAsync();
            
        if (log == null)
        {
            return SwapResponse()
                .WithErrorToast("Audit log entry not found")
                .Build();
        }
        
        return PartialView(AuditViews.Partials.AuditDetail, log);
    }
    
    /// <summary>
    /// Returns stats for the dashboard display.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Stats()
    {
        var stats = await GetStatsAsync();
        return PartialView(AuditViews.Partials.AuditStats, stats);
    }
    
    private async Task<AuditStatsDto> GetStatsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        
        return new AuditStatsDto
        {
            TotalAuditLogs = await _auditDb.AuditLogs.CountAsync(),
            TotalLoginAudits = await _auditDb.LoginAudits.CountAsync(),
            TodayChanges = await _auditDb.AuditLogs
                .Where(x => x.Timestamp >= today && x.Timestamp < tomorrow)
                .CountAsync(),
            TodayLogins = await _auditDb.LoginAudits
                .Where(x => x.Timestamp >= today && x.Timestamp < tomorrow && x.Action == LoginAction.Login)
                .CountAsync(),
            FailedLoginsToday = await _auditDb.LoginAudits
                .Where(x => x.Timestamp >= today && x.Timestamp < tomorrow && !x.Success)
                .CountAsync(),
            EntityTypes = await GetEntityTypesAsync(),
            TopUsers = await _auditDb.AuditLogs
                .Where(x => x.Timestamp >= today.AddDays(-7))
                .GroupBy(x => new { x.UserId, x.UserName })
                .Select(g => new UserActivityDto
                {
                    UserId = g.Key.UserId,
                    UserName = g.Key.UserName,
                    ActionCount = g.Count()
                })
                .OrderByDescending(x => x.ActionCount)
                .Take(5)
                .ToListAsync()
        };
    }
    
    private async Task<List<string>> GetEntityTypesAsync()
    {
        return await _auditDb.AuditLogs
            .Select(x => x.EntityType)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }
}

// ===== VIEW MODELS =====

/// <summary>
/// View model for audit filters partial.
/// </summary>
public class AuditFiltersViewModel
{
    public string? EntityType { get; set; }
    public AuditAction? Action { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Search { get; set; }
    public List<string> EntityTypes { get; set; } = new();
}

/// <summary>
/// View model for audit table partial.
/// </summary>
public class AuditTableViewModel
{
    public List<AuditLogDto> Logs { get; set; } = new();
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int Page { get; set; } = 1;
}

/// <summary>
/// View model for login filters partial.
/// </summary>
public class LoginFiltersViewModel
{
    public LoginAction? Action { get; set; }
    public bool? Success { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Search { get; set; }
}

/// <summary>
/// View model for login table partial.
/// </summary>
public class LoginTableViewModel
{
    public List<LoginAuditDto> Logs { get; set; } = new();
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int Page { get; set; } = 1;
}
