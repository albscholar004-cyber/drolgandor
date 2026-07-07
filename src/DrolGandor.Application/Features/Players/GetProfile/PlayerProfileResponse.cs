namespace DrolGandor.Application.Features.Players.GetProfile;

public sealed record PlayerProfileResponse(
    Guid PlayerProfileId,
    string DisplayName,
    int Level,
    long Experience,
    VillageSummary Village);

public sealed record VillageSummary(
    Guid VillageId,
    string Name,
    int Essence,
    int Spirit,
    IReadOnlyCollection<BuildingSummary> Buildings);

public sealed record BuildingSummary(
    Guid BuildingId,
    string Type,
    int Level,
    int GridX,
    int GridY);
