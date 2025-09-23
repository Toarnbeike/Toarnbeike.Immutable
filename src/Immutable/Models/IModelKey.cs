using Toarnbeike.Immutable.Abstractions.Models;

namespace Toarnbeike.Immutable.Models;

/// <summary>
/// Strongly typed model key interface.
/// </summary>
public interface IModelKey<out TSelf> : IModelKey
    where TSelf : struct, IModelKey<TSelf>
{
    /// <summary>
    /// Creates a new instance of <typeparam name="TSelf" /> with a new Version 7 GUID.
    /// Uses Guid.CreateVersion7() for lexicographically sortable keys.
    /// </summary>
    /// <returns>A new <typeparam name="TSelf" /> instance.</returns>
    static abstract TSelf New();

    /// <summary>
    /// Creates a new empty <typeparam name="TSelf" />.
    /// </summary>
    /// <returns>An empty <typeparam name="TSelf" /> instance.</returns>
    // ReSharper disable once UnassignedGetOnlyAutoProperty
    static TSelf Empty { get; }
}