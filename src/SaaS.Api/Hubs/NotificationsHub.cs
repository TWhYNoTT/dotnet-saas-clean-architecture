using Microsoft.AspNetCore.SignalR;

namespace SaaS.Api.Hubs;

public sealed class NotificationsHub : Hub
{
    public async Task JoinTenantChannel(string tenantId)
    {
        if (string.IsNullOrWhiteSpace(tenantId)) return;
        await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant:{tenantId.Trim().ToLowerInvariant()}");
    }
}
