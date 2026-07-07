namespace DrolGandor.Infrastructure.Services;

/// <summary>Bound from configuration section "Jwt". Secret must be
/// overridden via environment variable / user-secrets in real deployments
/// — never commit a real secret to appsettings.json.</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int AccessTokenLifetimeMinutes { get; set; } = 15;
    public int RefreshTokenLifetimeDays { get; set; } = 30;
}
