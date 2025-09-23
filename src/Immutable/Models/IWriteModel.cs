using Toarnbeike.Immutable.Abstractions.Models;

namespace Toarnbeike.Immutable.Models;

/// <summary>
/// Contract for a domain entity with a strongly typed identifier.
/// </summary>
/// <typeparam name="TKey">The type of the key, should be a <c>readonly record struct</c> that inherits <see cref="IModelKey{TSelf}"/></typeparam>
public interface IWriteModel<out TKey> : IWriteModel
    where TKey : struct, IModelKey<TKey>
{
    /// <summary>
    /// Unique strongly typed identifier for the entity.
    /// </summary>
    TKey Id { get; }
}