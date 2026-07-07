using DrolGandor.Application.Common.Interfaces;
using DrolGandor.Application.Common.Models;
using DrolGandor.Domain.Entities;
using MediatR;

namespace DrolGandor.Application.Features.Auth.Register;

/// <summary>
/// Orchestrates the full "new player" flow in a single transaction:
/// create User -> create PlayerProfile -> generate starter Village
/// (with buildings) -> issue tokens. All-or-nothing: if any step fails
/// we don't want a User without a village, or a player who can't log in.
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IVillageGeneratorService _villageGenerator;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IVillageGeneratorService villageGenerator)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _villageGenerator = villageGenerator;
    }

    public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            return Result.Failure<RegisterResponse>(
                Error.Conflict("Auth.EmailAlreadyExists", "An account with this email already exists."));

        if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
            return Result.Failure<RegisterResponse>(
                Error.Conflict("Auth.UsernameAlreadyExists", "This username is already taken."));

        var user = new User
        {
            Email = request.Email.Trim().ToLowerInvariant(),
            Username = request.Username.Trim(),
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        var playerProfile = new PlayerProfile
        {
            User = user,
            DisplayName = request.Username.Trim(),
            Level = 1,
            Experience = 0
        };
        user.PlayerProfile = playerProfile;

        var village = _villageGenerator.GenerateStarterVillage(playerProfile.Id, request.VillageName);
        playerProfile.Village = village;

        _userRepository.Add(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var rawRefreshToken = _jwtTokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _jwtTokenService.HashRefreshToken(rawRefreshToken),
            ExpiresAtUtc = DateTime.UtcNow.Add(_jwtTokenService.RefreshTokenLifetime)
        };
        _refreshTokenRepository.Add(refreshToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new RegisterResponse(
            user.Id,
            user.Email,
            user.Username,
            playerProfile.Id,
            village.Id,
            accessToken,
            rawRefreshToken));
    }
}
