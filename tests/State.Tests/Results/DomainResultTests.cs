using Toarnbeike.Results;
using Toarnbeike.Results.Failures;
using Toarnbeike.Results.TestExtensions;
using Toarnbeike.State.Results;

namespace Toarnbeike.State.Tests.Results;

public class DomainResultTests
{
    [Test]
    public void TryGetFailure_ReturnsFalse_OnSuccess()
    {
        var aggregate = new TestAggregate("ok");

        var result = Result.Success(aggregate);

        DomainResult<TestAggregate> domainResult = result;

        domainResult.TryGetFailure(out var failure).ShouldBeFalse();
        failure.ShouldBeNull();
    }

    [Test]
    public void TryGetFailure_ReturnsTrue_OnFailure()
    {
        var failure = new SimpleFailure("code", "message");
        Result<TestAggregate> result = failure;

        result.TryGetFailure(out var actual).ShouldBeTrue();
        actual.ShouldBe(failure);
    }

    [Test]
    public void ImplicitConversion_FromValue_CreatesSuccessDomainResult()
    {
        var aggregate = new TestAggregate("ok");
        DomainResult<TestAggregate> result = aggregate;

        result.IsSuccess.ShouldBeTrue();
        result.IsFailure.ShouldBeFalse();
        result.InnerResult.ShouldBeSuccess().ShouldBe(aggregate);
        result.DomainEvents.ShouldBeEmpty();
    }

    [Test]
    public void ImplicitConversion_FromFailureResult_PreservesFailure()
    {
        var failure = new SimpleFailure("code","message");
        Result<TestAggregate> result = failure;

        DomainResult<TestAggregate> domainResult = result;

        domainResult.IsFailure.ShouldBeTrue();
        domainResult.TryGetFailure(out var actual).ShouldBeTrue();
        actual.ShouldBe(failure);
    }

    [Test]
    public void ImplicitConversion_FromSuccessResult_PreservesValue()
    {
        var aggregate = new TestAggregate("ok");
        var result = Result.Success(aggregate);

        DomainResult<TestAggregate> domainResult = result;

        domainResult.IsSuccess.ShouldBeTrue();
        domainResult.InnerResult.ShouldBe(result);
    }

    [Test]
    public void WithEvents_AddsEvents()
    {
        var aggregate = new TestAggregate("ok");
        var result = Result.Success(aggregate);

        var e1 = TestDomainEvent.Create("e1");
        var e2 = TestDomainEvent.Create("e2");

        var domainResult = result.WithEvents(e1, e2);

        domainResult.DomainEvents.Count().ShouldBe(2);
        domainResult.DomainEvents.ShouldContain(e1);
        domainResult.DomainEvents.ShouldContain(e2);
    }

    [Test]
    public void WithEvents_OnFailure_KeepsFailure()
    {
        var failure = new SimpleFailure("code", "message");
        var e1 = TestDomainEvent.Create("e1");

        var result = ((Result<TestAggregate>)failure).WithEvents(e1);

        result.IsFailure.ShouldBeTrue();
        result.DomainEvents.ShouldContain(e1);
    }
}