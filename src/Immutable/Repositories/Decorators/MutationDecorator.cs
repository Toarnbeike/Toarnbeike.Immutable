using Toarnbeike.Immutable.Models;
using Toarnbeike.Immutable.Mutations;
using Toarnbeike.Results;
using Toarnbeike.Results.Extensions;

namespace Toarnbeike.Immutable.Repositories.Decorators;

/// <summary>
/// Wrap the modifications to the model collection in a mutation and store these.
/// </summary>
public class MutationDecorator<TEntity, TKey>
    (IWriteModelRepository<TEntity, TKey> inner, IMutationStore mutationStore) :
    WriteModelRepositoryDecorator<TEntity, TKey>(inner)
    where TEntity : IWriteModel<TKey>
    where TKey : struct, IModelKey<TKey>
{
    public override Result<TEntity> Add(TEntity entity, string? changeDescription = null)
    {
        return base.Add(entity, null)
            .Tap(_ => mutationStore.RegisterMutation(new Mutation(
                () => base.Remove(entity.Id, null),
                () => base.Add(entity, null),
                changeDescription)));
    }

    public override Result<TEntity> Update(TEntity updatedEntity, string? changeDescription = null)
    {
        return base.Update(updatedEntity, null)
            .Tap(originalEntity => mutationStore.RegisterMutation(new Mutation(
                () => base.Update(originalEntity, null),
                () => base.Update(updatedEntity, null),
                changeDescription)));
    }

    public override Result<TEntity> Remove(TKey id, string? changeDescription = null)
    {
        return base.Remove(id, null)
            .Tap(originalEntity => mutationStore.RegisterMutation(new Mutation(
                () => base.Add(originalEntity, null),
                () => base.Remove(id, null),
                changeDescription)));
    }
}