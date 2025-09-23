namespace Toarnbeike.Immutable.Models;

/// <summary>
/// Base record for an immutable write model with a unique strongly typed key.
/// </summary>
/// <typeparam name="TKey"></typeparam>
public abstract record WriteModel<TKey> : IWriteModel<TKey>
    where TKey : struct, IModelKey<TKey>
{
    /// <inheritdoc />
    public TKey Id { get; }

    /// <summary>
    /// Constructor for a new write model with a generated ID.
    /// </summary>
    protected WriteModel()
    {
        Id = TKey.New();
    }

    /// <summary>
    /// Constructor for an existing write model with a specified key.
    /// </summary>
    /// <param name="id">The id of the existing entity.</param>
    protected WriteModel(TKey id)
    {
        Id = id;
    }

    /// <inheritdoc />
    public Guid GetId() => Id.Value;
}