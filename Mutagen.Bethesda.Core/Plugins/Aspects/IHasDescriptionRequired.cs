using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda.Plugins.Aspects;

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface IHasDescriptionRequired : IHasDescriptionRequiredGetter, IMajorRecordQueryable
{
    /// <summary>
    /// The description of the record
    /// </summary>
    new String Description { get; set; }
}

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface IHasDescriptionRequiredGetter : IMajorRecordQueryableGetter
{
    /// <summary>
    /// The description of the record
    /// </summary>
    String Description { get; }
}
