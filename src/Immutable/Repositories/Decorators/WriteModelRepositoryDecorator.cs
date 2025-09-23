using System.Collections.ObjectModel;
using Toarnbeike.Immutable.Models;
using Toarnbeike.Results;

namespace Toarnbeike.Immutable.Repositories.Decorators;

public abstract class WriteModelRepositoryDecorator<TModel, TKey>(IWriteModelRepository<TModel, TKey> inner) : IWriteModelRepository<TModel, TKey>
    where TModel : IWriteModel<TKey> 
    where TKey : struct, IModelKey<TKey>
{
    public ReadOnlyDictionary<TKey, TModel> Models => inner.Models;

    public virtual Result<TModel> Add(TModel model, string? changeDescription = null) => 
        inner.Add(model, changeDescription);

    public virtual Result<TModel> Update(TModel updatedModel, string? changeDescription = null) =>
        inner.Update(updatedModel, changeDescription);

    public virtual Result<TModel> Remove(TKey id, string? changeDescription = null) =>
        inner.Remove(id, changeDescription);
}