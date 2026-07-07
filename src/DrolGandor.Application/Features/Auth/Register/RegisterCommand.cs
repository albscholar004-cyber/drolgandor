using DrolGandor.Application.Common.Models;
using MediatR;

namespace DrolGandor.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string Email,
    string Username,
    string Password,
    string VillageName) : IRequest<Result<RegisterResponse>>;
