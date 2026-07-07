using DrolGandor.Domain.Common;

namespace DrolGandor.Domain.Entities;

/// <summary>
/// A player's base. Resource fields live here (not on PlayerProfile)
/// because resources are village-scoped, which matches the eventual
/// multi-village model and keeps profile = identity, village = economy.
/// </summary>
public class Village : BaseEntity
{
    public Guid PlayerProfileId { get; set; }
    public PlayerProfile PlayerProfile { get; set; } = default!;

    public string Name { get; set; } = default!;
    public int Essence { get; set; }
    public int Spirit { get; set; }

    public ICollection<Building> Buildings { get; set; } = new List<Building>();
}
