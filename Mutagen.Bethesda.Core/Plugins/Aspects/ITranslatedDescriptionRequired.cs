using Mutagen.Bethesda.Strings;

namespace Mutagen.Bethesda.Plugins.Aspects;

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface ITranslatedDescriptionRequired : ITranslatedDescriptionRequiredGetter, IHasDescriptionRequired
{
    /// <summary>
    /// The description of the record
    /// </summary>
    new TranslatedString Description { get; set; }
}

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface ITranslatedDescriptionRequiredGetter : IHasDescriptionRequiredGetter
{
    /// <summary>
    /// The description of the record
    /// </summary>
    new ITranslatedStringGetter Description { get; }
}
