using Toarnbeike.State.DomainModels.Markers;

namespace Toarnbeike.State.Tests.Results;

public sealed record TestAggregate(string Value) : IAggregateMarker;