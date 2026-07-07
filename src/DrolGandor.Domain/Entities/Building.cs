using DrolGandor.Domain.Common;
using DrolGandor.Domain.Enums;

namespace DrolGandor.Domain.Entities;

/// <summary>
/// A single placed building instance. Position fields support a grid-based
/// village layout (matching the Monsterra/CoC base-building style) without
/// committing to a specific grid-rendering implementation yet.
/// </summary>
public class Building : BaseEntity
{
    public Guid VillageId { get; set; }
    public Village Village { get; set; } = default!;

    public BuildingType Type { get; set; }
    public int Level { get; set; } = 1;
    public int GridX { get; set; }
    public int GridY { get; set; }
}
