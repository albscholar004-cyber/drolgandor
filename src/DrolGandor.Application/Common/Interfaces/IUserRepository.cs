using DrolGandor.Domain.Entities;

namespace DrolGandor.Application.Common.Interfaces;

/// <summary>
/// Repository used ONLY for auth-critical user lookups that are reused
/// across multiple slices (Register, Login, token refresh, current-user
/// resolution). Everything else touches Users via IApplicationDbContext
/// directly — see repository-pattern rationale in the architecture notes.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
    void Add(User user);
}
