using System.Security.Claims;

namespace Agency.Gateway.Middleware;

public class AgencyIsolationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AgencyIsolationMiddleware> _logger;

    public AgencyIsolationMiddleware(RequestDelegate next, ILogger<AgencyIsolationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Extract agency info from JWT token
        var agencyId = ExtractAgencyId(context);
        var userId = ExtractUserId(context);
        
        if (!string.IsNullOrEmpty(agencyId))
        {
            // Add agency context to request headers
            context.Request.Headers.Add("X-Agency-Id", agencyId);
            context.Request.Headers.Add("X-Tenant-Id", agencyId);
            
            _logger.LogInformation("Request from Agency: {AgencyId}, User: {UserId}", agencyId, userId);
        }

        if (!string.IsNullOrEmpty(userId))
        {
            context.Request.Headers.Add("X-User-Id", userId);
        }

        await _next(context);
    }

    private string? ExtractAgencyId(HttpContext context)
    {
        // Extract from JWT claims
        var user = context.User;
        return user?.FindFirst("agency_id")?.Value ?? 
               user?.FindFirst("agencyId")?.Value ??
               user?.FindFirst(ClaimTypes.GroupSid)?.Value;
    }

    private string? ExtractUserId(HttpContext context)
    {
        // Extract from JWT claims
        var user = context.User;
        return user?.FindFirst("sub")?.Value ?? 
               user?.FindFirst("user_id")?.Value ??
               user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
