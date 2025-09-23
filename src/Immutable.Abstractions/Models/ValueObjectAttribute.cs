namespace Toarnbeike.Immutable.Abstractions.Models;

[AttributeUsage(AttributeTargets.Class)]
public class ValueObjectAttribute : Attribute
{
    /// <summary>
    /// The prefix used for the value object when serialized to json.
    /// </summary>
    public string? Prefix { get; set; }
}