using System.Collections.ObjectModel;
using Toarnbeike.Immutable.Models;
using Toarnbeike.Results;
using Toarnbeike.Results.Extensions;

namespace Toarnbeike.Immutable.Repositories;

/// <summary>
/// Base class for write model repository implementations.
/// Provides default implementations for common CRUD operations while delegating
/// storage to a <see cref="Dictionary{TKey, TValue}"/> that is injected
/// by the source-generated concrete implementation.
/// </summary>
/// <typeparam name="TModel">The aggregate root entity type that implements <see cref="IWriteModel{TKey}"/></typeparam>
/// <typeparam name="TKey">The strongly typed entity key that implements <see cref="IModelKey{TSelf}"/></typeparam>
public class WriteModelRepository<TModel, TKey>(Dictionary<TKey, TModel> models) : IWriteModelRepository<TModel, TKey>
    where TModel : IWriteModel<TKey>
    where TKey : struct, IModelKey<TKey>
{
    private readonly string _modelName = typeof(TModel).Name;

    /// <summary>
    /// The underlying storage collection for models. This field is populated by the 
    /// concrete implementation with a reference to the appropriate collection from the DataContext.
    /// </summary>
    public ReadOnlyDictionary<TKey, TModel> Models => models.AsReadOnly();

    /// <inheritdoc />
    public Result<TModel> Add(TModel model, string? changeDescription = null) =>
        Result.Success(model)
            .Check(mod => !models.ContainsKey(mod.Id), () =>
                new Failure(_modelName, $"{_modelName} with id {model.Id} already exists."))
            .Tap(mod => models.Add(mod.Id, model));

    /// <inheritdoc />
    public Result<TModel> Update(TModel updatedModel, string? changeDescription = null) =>
        models.TryGetValue(updatedModel.Id, out var originalEntity)
            ? Result.Success(originalEntity).Tap(_ => models[updatedModel.Id] = updatedModel)
            : new Failure(_modelName, $"{_modelName} with id {updatedModel.Id} not found.");

    /// <inheritdoc />
    public Result<TModel> Remove(TKey id, string? changeDescription = null) =>
        models.TryGetValue(id, out var originalModel)
            ? Result.Success(originalModel).Tap(_ => models.Remove(id))
            : new Failure(_modelName, $"{_modelName} with id {id} not found.");
}