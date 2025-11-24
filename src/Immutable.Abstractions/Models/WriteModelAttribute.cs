namespace Toarnbeike.Immutable.Abstractions.Models;

[AttributeUsage(AttributeTargets.Class)]
public class WriteModelAttribute : Attribute
{
    /// <summary>
    /// The name of the model when used pluralized, e.g., as a collection name in the dataContext.
    /// </summary>
    public string? PluralName { get; set; }
}