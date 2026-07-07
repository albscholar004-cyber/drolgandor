namespace DrolGandor.Application.Features.Auth.Login;

public sealed record LoginResponse(
    Guid UserId,
    string Email,
    string Username,
    string AccessToken,
    string RefreshToken);
