using DrolGandor.Domain.Common;
using DrolGandor.Domain.Enums;

namespace DrolGandor.Domain.Entities;

/// <summary>
/// Opaque, random refresh token stored hashed. Rotation-on-use is enforced
/// at the application layer: each refresh issues a new token and marks
/// this one as Used, so replay of a stolen-but-already-used token is
/// detectable (token-family reuse detection can be layered on later).
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string TokenHash { get; set; } = default!;
    public DateTime ExpiresAtUtc { get; set; }
    public RefreshTokenStatus Status { get; set; } = RefreshTokenStatus.Active;

    public string? CreatedByIp { get; set; }
    public string? RevokedByIp { get; set; }
    public Guid? ReplacedByTokenId { get; set; }

    public bool IsActive => Status == RefreshTokenStatus.Active && ExpiresAtUtc > DateTime.UtcNow;
}
