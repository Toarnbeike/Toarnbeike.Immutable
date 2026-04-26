using Toarnbeike.Optional;

namespace Toarnbeike.State.DomainModels;

/// <summary>
/// Marks that the object is soft-deleted, that is, a deletion flag is added, with some metadata.
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// Flag that indicates that this item is (soft) deleted.
    /// </summary>
    bool IsDeleted { get; }

    /// <summary>
    /// The date and time this object was deleted.
    /// </summary>
    Option<DateTime> DeletedAt { get; }

    /// <summary>
    /// The username of the person who ordered the deletion of this item.
    /// </summary>
    Option<string> DeletedBy { get; }
}