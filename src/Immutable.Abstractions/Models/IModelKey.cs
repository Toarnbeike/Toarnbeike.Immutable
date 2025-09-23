namespace Toarnbeike.Immutable.Abstractions.Models;

/// <summary>
/// Strongly typed entity key interface.
/// </summary>
public interface IModelKey 
{
    /// <summary>
    /// Internal value of the entity key.
    /// Preferable use <code>Guid.CreateVersion7()</code> for the construction
    /// of lexicographically sortable keys.
    /// </summary>
    Guid Value { get; }
}