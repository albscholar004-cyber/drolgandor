using DrolGandor.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrolGandor.Infrastructure.Persistence;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RefreshTokenRepository(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public Task<Domain.Entities.RefreshToken?> GetByTokenHashAsync(
        string tokenHash, CancellationToken cancellationToken = default) =>
        _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

    public void Add(Domain.Entities.RefreshToken refreshToken) => _dbContext.RefreshTokens.Add(refreshToken);
}
