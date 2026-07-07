using DrolGandor.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DrolGandor.Infrastructure.Services;

/// <summary>
/// Wraps ASP.NET Core Identity's PBKDF2-based hasher. Reusing a
/// battle-tested implementation instead of hand-rolling hashing.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _inner = new();

    public string Hash(string password) => _inner.HashPassword(new object(), password);

    public bool Verify(string password, string hash)
    {
        var result = _inner.VerifyHashedPassword(new object(), hash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
