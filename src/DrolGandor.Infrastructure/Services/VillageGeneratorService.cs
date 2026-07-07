using DrolGandor.Application.Common.Interfaces;
using DrolGandor.Domain.Entities;
using DrolGandor.Domain.Enums;

namespace DrolGandor.Infrastructure.Services;

/// <summary>
/// Sprint 1 starter layout: one of each core economy building, placed on
/// fixed grid coordinates. Values here are intentionally simple/config-
/// free for now; a future sprint can move these into a data-driven
/// "starter layout" definition without changing the interface.
/// </summary>
public class VillageGeneratorService : IVillageGeneratorService
{
    private const int StartingEssence = 500;
    private const int StartingSpirit = 500;

    public Village GenerateStarterVillage(Guid playerProfileId, string villageName)
    {
        var village = new Village
        {
            PlayerProfileId = playerProfileId,
            Name = villageName,
            Essence = StartingEssence,
            Spirit = StartingSpirit
        };

        village.Buildings.Add(new Building { Village = village, Type = BuildingType.TribalHall, Level = 1, GridX = 4, GridY = 4 });
        village.Buildings.Add(new Building { Village = village, Type = BuildingType.EssenceExtractor, Level = 1, GridX = 2, GridY = 2 });
        village.Buildings.Add(new Building { Village = village, Type = BuildingType.SpiritGrove, Level = 1, GridX = 6, GridY = 2 });
        village.Buildings.Add(new Building { Village = village, Type = BuildingType.BeastRanch, Level = 1, GridX = 2, GridY = 6 });

        return village;
    }
}
