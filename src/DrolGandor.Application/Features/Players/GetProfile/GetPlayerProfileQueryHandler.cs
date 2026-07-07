using DrolGandor.Application.Common.Interfaces;
using DrolGandor.Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace DrolGandor.Application.Features.Players.GetProfile;

/// <summary>
/// Read-only query. Goes straight through IApplicationDbContext (no
/// repository) since this is a single, use-case-specific projection —
/// exactly the kind of query the vertical-slice/no-generic-repository
/// approach is meant for.
/// </summary>
public class GetPlayerProfileQueryHandler
    : IRequestHandler<GetPlayerProfileQuery, Result<PlayerProfileResponse>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetPlayerProfileQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<PlayerProfileResponse>> Handle(
        GetPlayerProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await _dbContext.PlayerProfiles
            .AsNoTracking()
            .Include(p => p.Village)
                .ThenInclude(v => v!.Buildings)
            .FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken);

        if (profile is null || profile.Village is null)
            return Result.Failure<PlayerProfileResponse>(
                Error.NotFound("Player.NotFound", "Player profile was not found."));

        var response = new PlayerProfileResponse(
            profile.Id,
            profile.DisplayName,
            profile.Level,
            profile.Experience,
            new VillageSummary(
                profile.Village.Id,
                profile.Village.Name,
                profile.Village.Essence,
                profile.Village.Spirit,
                profile.Village.Buildings
                    .Select(b => new BuildingSummary(b.Id, b.Type.ToString(), b.Level, b.GridX, b.GridY))
                    .ToList()));

        return Result.Success(response);
    }
}
