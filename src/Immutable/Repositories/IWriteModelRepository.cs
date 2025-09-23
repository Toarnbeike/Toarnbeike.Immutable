using System.Collections.ObjectModel;
using Toarnbeike.Immutable.Models;
using Toarnbeike.Results;

namespace Toarnbeike.Immutable.Repositories;

public interface IWriteModelRepository<TModel, TKey>
    where TModel : IWriteModel<TKey>
    where TKey : struct, IModelKey<TKey>
{
    /// <summary>
    /// Collection of all models in the repository.
    /// </summary>
    ReadOnlyDictionary<TKey, TModel> Models { get; }
    
    /// <summary>
    /// Adds a new model to the repository.
    /// </summary>
    /// <param name="model">The model to add</param>
    /// <param name="changeDescription">Optional description of the change for undo/redo tracking</param>
    /// <returns>A <see cref="Result"/> indicating success or failure of the operation</returns>
    /// <remarks>Fails if a model with the same ID already exists</remarks>
    Result<TModel> Add(TModel model, string? changeDescription = null);
    
    /// <summary>
    /// Updates an existing model in the repository.
    /// </summary>
    /// <param name="updatedModel">The updated model</param>
    /// <param name="changeDescription">Optional description of the change for undo/redo tracking</param>
    /// <returns>A <see cref="Result"/> indicating success or failure of the operation</returns>
    /// <remarks>Fails if the model does not exist</remarks>
    Result<TModel> Update(TModel updatedModel, string? changeDescription = null);
    
    /// <summary>
    /// Removes a model from the repository by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the model to remove</param>
    /// <param name="changeDescription">Optional description of the change for undo/redo tracking</param>
    /// <returns>A <see cref="Result"/> indicating success or failure of the operation</returns>
    /// <remarks>Fails if the model does not exist</remarks>
    Result<TModel> Remove(TKey id, string? changeDescription = null);
}