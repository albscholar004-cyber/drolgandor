namespace DrolGandor.Application.Features.Auth.Register;

public sealed record RegisterResponse(
    Guid UserId,
    string Email,
    string Username,
    Guid PlayerProfileId,
    Guid VillageId,
    string AccessToken,
    string RefreshToken);
