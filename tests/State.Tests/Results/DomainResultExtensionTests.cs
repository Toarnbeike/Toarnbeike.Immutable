using Toarnbeike.Results;
using Toarnbeike.State.Results;

namespace Toarnbeike.State.Tests.Results;

public class DomainResultExtensionTests
{
    [Test]
    public void AddEvents_AppendsEvents()
    {
        var aggregate = new TestAggregate("ok");

        var e1 = TestDomainEvent.Create("e1");
        var e2 = TestDomainEvent.Create("e2");

        var result = Result.Success(aggregate)
            .WithEvents(e1)
            .AddEvents(e2);

        var events = result.DomainEvents.ToList();

        events.Count.ShouldBe(2);
        events[0].ShouldBe(e1);
        events[1].ShouldBe(e2);
    }

    [Test]
    public void AddEvents_ReturnsNewInstance_KeepsOriginalImmutable()
    {
        var aggregate = new TestAggregate("ok");
        var e1 = TestDomainEvent.Create("e1");
        var e2 = TestDomainEvent.Create("e2");

        var original = Result.Success(aggregate).WithEvents(e1);
        var updated = original.AddEvents(e2);

        original.DomainEvents.Count().ShouldBe(1);
        updated.DomainEvents.Count().ShouldBe(2);

        original.DomainEvents.ShouldNotBeSameAs(updated.DomainEvents);
    }

    [Test]
    public void AddEvents_WithoutEvents_ReturnsOriginal()
    {
        var aggregate = new TestAggregate("ok");
        var e1 = TestDomainEvent.Create("e1");

        var result = Result.Success(aggregate)
            .WithEvents(e1)
            .AddEvents();

        result.DomainEvents.Count().ShouldBe(1);
        result.DomainEvents.ShouldContain(e1);
    }

    [Test]
    public void ShouldBeSuccess_ReturnsValue()
    {
        var aggregate = new TestAggregate("ok");

        var result = Result.Success(aggregate)
            .WithEvents()
            .ShouldBeSuccess();

        result.ShouldBe(aggregate);
    }
}