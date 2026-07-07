using DrolGandor.Domain.Entities;

namespace DrolGandor.Application.Common.Interfaces;

/// <summary>
/// Generates access tokens (signed JWTs) and raw refresh tokens
/// (opaque random strings; the service only generates/hashes, storage
/// and rotation policy live in the handlers).
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string rawToken);
    TimeSpan AccessTokenLifetime { get; }
    TimeSpan RefreshTokenLifetime { get; }
}
