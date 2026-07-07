using DrolGandor.Domain.Common;

namespace DrolGandor.Domain.Entities;

/// <summary>
/// In-game identity and progression. One-to-one with User, one-to-one
/// with Village in Sprint 1 (a player owns exactly one village; multi-
/// village support can be added later without breaking this shape since
/// the FK lives on Village, not here).
/// </summary>
public class PlayerProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string DisplayName { get; set; } = default!;
    public int Level { get; set; } = 1;
    public long Experience { get; set; } = 0;

    public Village? Village { get; set; }
}
