using DrolGandor.Application.Common.Models;
using MediatR;

namespace DrolGandor.Application.Features.Players.GetProfile;

public sealed record GetPlayerProfileQuery(Guid UserId) : IRequest<Result<PlayerProfileResponse>>;
