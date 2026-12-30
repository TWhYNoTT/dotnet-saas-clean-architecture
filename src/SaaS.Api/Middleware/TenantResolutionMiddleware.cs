namespace SaaS.Api.Middleware;

public interface ITenantContext
{
    string TenantId { get; }
    DateTime ResolvedAtUtc { get; }
    void SetTenant(string tenantId);
}

public sealed class TenantContext : ITenantContext
{
    public string TenantId { get; private set; } = "default";
    public DateTime ResolvedAtUtc { get; private set; } = DateTime.UtcNow;
    public void SetTenant(string tenantId) { TenantId = tenantId; ResolvedAtUtc = DateTime.UtcNow; }
}

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        var headerTenant = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        var hostPart = context.Request.Host.Host.Split('.').FirstOrDefault();
        var resolved = !string.IsNullOrWhiteSpace(headerTenant)
            ? headerTenant.Trim().ToLowerInvariant()
            : (!string.IsNullOrWhiteSpace(hostPart) && hostPart != "localhost" ? hostPart.ToLowerInvariant() : "default");

        tenantContext.SetTenant(resolved);
        await next(context);
    }
}
