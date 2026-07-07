using DrolGandor.Domain.Common;

namespace DrolGandor.Domain.Entities;

/// <summary>
/// Identity/auth record. Deliberately kept separate from PlayerProfile:
/// User = "who can log in", PlayerProfile = "who they are in-game".
/// This separation lets us later add multiple auth providers (Google,
/// Steam, etc.) without touching game data.
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public PlayerProfile? PlayerProfile { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
