using SaaS.Api.Hubs;
using SaaS.Api.Middleware;
using SaaS.Application.Features;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddSingleton<WebhookIdempotencyGuard>();

var app = builder.Build();
app.UseMiddleware<TenantResolutionMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", utc = DateTime.UtcNow }));
app.MapGet("/api/tenant/me", (ITenantContext tenant) => Results.Ok(new { tenant.TenantId, tenant.ResolvedAtUtc }));
app.MapPost("/api/webhooks/events/{eventId}", (string eventId, WebhookIdempotencyGuard guard) =>
{
    if (!guard.TryAcquire(eventId))
        return Results.Ok(new { status = "duplicate_ignored", eventId });
    return Results.Ok(new { status = "processed", eventId });
});
app.MapHub<NotificationsHub>("/hubs/notifications");

app.Run();
