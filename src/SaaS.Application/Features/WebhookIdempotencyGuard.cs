using System.Collections.Concurrent;

namespace SaaS.Application.Features;

public sealed class WebhookIdempotencyGuard
{
    private readonly ConcurrentDictionary<string, DateTime> _seen = new();
    public bool TryAcquire(string eventId) => _seen.TryAdd(eventId, DateTime.UtcNow);
}
