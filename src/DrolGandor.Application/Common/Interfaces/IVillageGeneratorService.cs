using DrolGandor.Domain.Entities;

namespace DrolGandor.Application.Common.Interfaces;

/// <summary>
/// Encapsulates "what does a brand-new village look like" so starter
/// layout/starting resources/building placement rules can evolve
/// (balancing changes, new starter buildings) without touching the
/// registration flow that calls it.
/// </summary>
public interface IVillageGeneratorService
{
    Village GenerateStarterVillage(Guid playerProfileId, string villageName);
}
