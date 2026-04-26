using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Toarnbeike.Results;
using Toarnbeike.State.DomainModels.Markers;
using Toarnbeike.State.Events;

namespace Toarnbeike.State.Results;

/// <summary>
/// Represents the result of a mutation of an aggregate.
/// Besides the result of the operation, it also contains a collection of domain events raised by the mutation.
/// </summary>
/// <typeparam name="TAggregate">The type of the aggregate that is modified and which is returned.</typeparam>
public readonly record struct DomainResult<TAggregate> : IResult where TAggregate : IAggregateMarker
{
    private readonly ImmutableList<IDomainEvent> _events;

    /// <summary>
    /// The encapsulated result, represents the result of the operation.
    /// </summary>
    public Result<TAggregate> InnerResult { get; }

    /// <inheritdoc cref="Result.IsSuccess"/>
    public bool IsSuccess => InnerResult.IsSuccess;

    /// <inheritdoc/>
    public bool IsFailure => InnerResult.IsFailure;

    /// <inheritdoc/>
    public bool TryGetFailure([NotNullWhen(true)] out Failure? failure) =>
        InnerResult.TryGetFailure(out failure);

    /// <summary>
    /// Collection of domain events raised as a result of the operation that returned this result.
    /// </summary>
    public IEnumerable<IDomainEvent> DomainEvents => _events;

    /// <summary>
    /// Implicitly convert a Result to a DomainResult. Useful when no domain events are raised.
    /// </summary>
    public static implicit operator DomainResult<TAggregate>(Result<TAggregate> result) => new(result);

    /// <summary>
    /// Implicitly convert an aggregate to a DomainResult. Useful when no result pipeline and no domain events are raised.
    /// </summary>
    public static implicit operator DomainResult<TAggregate>(TAggregate value) => new(Result.Success(value));

    /// <summary>
    /// Internal to allow this constructor to be used by factory methods (WithEvents on Result)
    /// </summary>
    internal DomainResult(Result<TAggregate> result, IEnumerable<IDomainEvent>? domainEvents = null) =>
        (InnerResult, _events) = (result, domainEvents?.ToImmutableList() ?? []);

    /// <summary>
    /// Internal to allow this method to be used by factory methods (AddEvent and AddEvents)
    /// </summary>
    internal DomainResult<TAggregate> AddDomainEvents(IEnumerable<IDomainEvent> events)
    {
        return new DomainResult<TAggregate>(InnerResult, _events.AddRange(events));
    }
}