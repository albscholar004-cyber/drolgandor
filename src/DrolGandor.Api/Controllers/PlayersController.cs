using DrolGandor.Application.Common.Interfaces;
using DrolGandor.Application.Features.Players.GetProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrolGandor.Api.Controllers;

[ApiController]
[Route("api/players")]
[Authorize]
public class PlayersController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUserService;

    public PlayersController(IMediator mediator, ICurrentUserService currentUserService) : base(mediator)
    {
        _currentUserService = currentUserService;
    }

    /// <summary>Returns the authenticated player's profile, level and village (with buildings).</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(PlayerProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlayerProfileResponse>> GetMyProfile(CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not { } userId)
            return Unauthorized();

        var result = await Mediator.Send(new GetPlayerProfileQuery(userId), cancellationToken);
        return HandleResult(result);
    }
}
