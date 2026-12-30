namespace SaaS.Domain.Entities;

public abstract class TenantEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string TenantId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
