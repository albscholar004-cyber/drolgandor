using DrolGandor.Application.Common.Interfaces;
using DrolGandor.Application.Common.Models;
using DrolGandor.Domain.Enums;
using MediatR;

namespace DrolGandor.Application.Features.Auth.RefreshToken;

/// <summary>
/// Implements rotation-on-use: the presented refresh token is marked
/// Used and a brand new one is issued and linked via ReplacedByTokenId.
/// If a token that is already Used/Revoked/Expired is presented again,
/// we fail closed — this is the first line of defense against replay
/// of a stolen refresh token.
/// </summary>
public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IApplicationDbContext dbContext,
        IJwtTokenService jwtTokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(
        RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _jwtTokenService.HashRefreshToken(request.RefreshToken);
        var existing = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (existing is null || !existing.IsActive)
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Auth.InvalidRefreshToken", "The refresh token is invalid or has expired."));

        var user = await _userRepository.GetByIdAsync(existing.UserId, cancellationToken);
        if (user is null || !user.IsActive)
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Auth.InvalidRefreshToken", "The refresh token is invalid or has expired."));

        var newRawToken = _jwtTokenService.GenerateRefreshToken();
        var newToken = new Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = _jwtTokenService.HashRefreshToken(newRawToken),
            ExpiresAtUtc = DateTime.UtcNow.Add(_jwtTokenService.RefreshTokenLifetime),
            CreatedByIp = request.IpAddress
        };

        existing.Status = RefreshTokenStatus.Used;
        existing.ReplacedByTokenId = newToken.Id;

        _refreshTokenRepository.Add(newToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        return Result.Success(new RefreshTokenResponse(accessToken, newRawToken));
    }
}
