using Toarnbeike.State.Events;

namespace Toarnbeike.State.Tests.Results;

public sealed record TestDomainEvent(Guid Id, DateTimeOffset OccuredAt, string Name) : IDomainEvent
{
    public static TestDomainEvent Create(string name) =>
        new(Guid.CreateVersion7(), DateTimeOffset.UtcNow, name);
}