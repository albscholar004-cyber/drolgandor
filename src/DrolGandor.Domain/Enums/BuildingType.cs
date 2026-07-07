namespace DrolGandor.Domain.Enums;

/// <summary>
/// Sprint 1 only defines economy/core buildings. Combat/defense/monster
/// buildings are intentionally excluded until the combat system sprint.
/// </summary>
public enum BuildingType
{
    TribalHall = 0,      // Town-hall equivalent; gates village level/unlocks
    EssenceExtractor = 1, // Primary resource generator ("gold mine" analog)
    SpiritGrove = 2,       // Secondary resource generator ("elixir" analog)
    BeastRanch = 3          // Population/unit-capacity building
}
