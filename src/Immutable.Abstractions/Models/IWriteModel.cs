namespace Toarnbeike.Immutable.Abstractions.Models;

/// <summary>
/// Contract for a domain entity.
/// When possible, prefer the use of <see cref="IWriteModelWriteModel"/> for a strongly typed Id.
/// </summary>
public interface IWriteModel
{
    /// <summary>
    /// Helper method to get the unique identifier of the entity.
    /// This is used for generic access, when the IModelKey{TKey} type is unknown.
    /// </summary>
    Guid GetId();
}