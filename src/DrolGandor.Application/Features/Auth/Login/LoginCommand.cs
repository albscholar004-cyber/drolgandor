using DrolGandor.Application.Common.Models;
using MediatR;

namespace DrolGandor.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;
