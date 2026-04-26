namespace Toarnbeike.State.Errors;

/// <summary>
/// Represents exceptions that occur when a business rule or domain constraint is violated within the application domain.
/// </summary>
/// <remarks>
/// Domain exceptions are used to signal violations of invariants in domain-driven design.
/// This exception indicates that an operation could not be completed because it would result in an invalid state according to the business rules.
/// Use this exception type as a base class for more specific domain-related exceptions to provide meaningful error handling and reporting.
/// Unlike a <see cref="DomainFailure"/>, a domain exception should be used in cases where prior checks should basically rule out the possibility of this issue.
/// E.g. during the creation of entity <see cref="DomainFailure"/>s should be used, whereas when filling readonly properties of the entity, this exception should be thrown.
/// </remarks>
public abstract class DomainException(string message, Type affectedDomainType) : Exception(message)
{
    public Type AffectedDomainType { get; } = affectedDomainType;
}