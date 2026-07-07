namespace DrolGandor.Application.Common.Interfaces;

/// <summary>
/// Resolves the authenticated user's id from the current HTTP context
/// (JWT claims). Kept as an abstraction so Application handlers never
/// touch HttpContext directly.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
}
