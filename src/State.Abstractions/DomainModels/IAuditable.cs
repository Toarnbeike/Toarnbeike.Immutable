using Toarnbeike.Optional;

namespace Toarnbeike.State.DomainModels;

/// <summary>
/// Marks that the object is audited, that is, creation and modification are tracked.
/// </summary>
public interface IAuditable
{
    /// <summary>
    /// The date and time this object was created.
    /// </summary>
    DateTime CreatedAt { get; }
    /// <summary>
    /// The username of the person who ordered the creation of this item.
    /// </summary>
    string CreatedBy { get; }

    /// <summary>
    /// The date and time this object was last modified.
    /// </summary>
    Option<DateTime> LastModifiedAt { get; }

    /// <summary>
    /// The username of the person who ordered the modification of this item.
    /// </summary>
    Option<string> ModifiedBy { get; }
}