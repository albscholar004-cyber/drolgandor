using DrolGandor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrolGandor.Application.Common.Interfaces;

/// <summary>
/// Application-layer abstraction over EF Core's DbContext. We expose
/// DbSet properties directly (vertical-slice style) rather than wrapping
/// every entity in a generic repository — handlers use EF/LINQ directly,
/// which keeps query logic close to the use case that needs it.
/// A dedicated IUserRepository/IRefreshTokenRepository is still used
/// for auth lookups, since those are reused across multiple slices.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<PlayerProfile> PlayerProfiles { get; }
    DbSet<Village> Villages { get; }
    DbSet<Building> Buildings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
