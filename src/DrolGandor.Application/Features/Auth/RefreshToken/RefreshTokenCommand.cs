using DrolGandor.Application.Common.Models;
using MediatR;

namespace DrolGandor.Application.Features.Auth.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken, string? IpAddress)
    : IRequest<Result<RefreshTokenResponse>>;
