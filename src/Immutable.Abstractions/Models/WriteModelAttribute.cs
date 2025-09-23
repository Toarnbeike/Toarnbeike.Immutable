namespace Toarnbeike.Immutable.Abstractions.Models;

[AttributeUsage(AttributeTargets.Class)]
public class WriteModelAttribute : Attribute
{
    /// <summary>
    /// Version number of the writeModel. Allows for migration type logic.
    /// Defaults to 1 for the initial version.
    /// Incrementing this version requires a SnapshotMigration to keep compatibility with older versions.
    /// It is unnecessary to increase the version while no older snapshots are in active use.
    /// </summary>
    public int Version { get; set; } = 1; 
    
    /// <summary>
    /// The name of the model when used pluralized, e.g., as a collection name in the dataContext.
    /// </summary>
    public string? PluralName { get; set; }
}