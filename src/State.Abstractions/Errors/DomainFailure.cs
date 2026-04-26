using Toarnbeike.Results;

namespace Toarnbeike.State.Errors;

/// <summary>
/// Represents failures that occur when a business rule or domain constraint is violated within the application domain.
/// </summary>
/// <remarks>
/// Domain failures are used to signal violations of invariants in domain-driven design.
/// This failure type indicates that an operation could not be completed because it would result in an invalid state according to the business rules.
/// Use this failure type as a base class for more specific domain-related exceptions to provide meaningful error handling and reporting.
/// Unlike a <see cref="DomainException"/>, a domain failure should be used in any cases where the possibility of being in an invalid state is not zero.
/// E.g. during the creation of entity failures should be used, whereas when filling readonly properties of the entity, a <see cref="DomainException"/> should be thrown.
/// </remarks>
public abstract record DomainFailure : Failure
{
    public Type AffectedDomainType { get; }

    protected DomainFailure(string message, Type affectedDomainType) 
    {
        Message = message;
        AffectedDomainType = affectedDomainType;
    }
}