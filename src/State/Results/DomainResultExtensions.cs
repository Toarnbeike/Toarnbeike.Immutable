using Toarnbeike.Results;
using Toarnbeike.Results.TestExtensions;
using Toarnbeike.State.DomainModels.Markers;
using Toarnbeike.State.Events;

namespace Toarnbeike.State.Results;

public static class DomainResultExtensions
{
    /// <summary>
    /// Create a <see cref="DomainResult{TAggregate}"/> by adding a set of domain events.
    /// </summary>
    public static DomainResult<TAggregate> WithEvents<TAggregate>(this Result<TAggregate> result, params IEnumerable<IDomainEvent> events) 
        where TAggregate : IAggregateMarker =>
        new(result, events);

    /// <param name="domainResult">The domain result to extend</param>
    extension<TAggregate>(DomainResult<TAggregate> domainResult) where TAggregate : IAggregateMarker
    {
        /// <summary>
        /// Add one or more events.
        /// </summary>
        /// <param name="events">The events to add.</param>
        /// <returns>A new instance of the DomainResult.</returns>
        public DomainResult<TAggregate> AddEvents(params IDomainEvent[] events) =>
            domainResult.AddDomainEvents(events);

        /// <summary>
        /// Verify that the underlying result is a success and return the payload, that is, the aggregate that is the result of the domain operation.
        /// </summary>
        public TAggregate ShouldBeSuccess() => domainResult.InnerResult.ShouldBeSuccess();
    }
}