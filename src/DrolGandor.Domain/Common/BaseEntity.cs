namespace DrolGandor.Domain.Common;

/// <summary>
/// Base type for all entities. Uses Guid keys so IDs can be generated
/// client-side (useful for offline village generation) and merge cleanly
/// across future sharding/scaling of the players table.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
