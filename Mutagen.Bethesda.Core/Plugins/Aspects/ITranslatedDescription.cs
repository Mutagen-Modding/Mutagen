using Mutagen.Bethesda.Strings;

namespace Mutagen.Bethesda.Plugins.Aspects;

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface ITranslatedDescription : ITranslatedDescriptionRequired, ITranslatedDescriptionGetter, IHasDescription
{
    /// <summary>
    /// The description of the record
    /// </summary>
    new TranslatedString? Description { get; set; }
}

/// <summary>
/// An interface implemented by Major Records that have descriptions
/// </summary>
public interface ITranslatedDescriptionGetter : ITranslatedDescriptionRequiredGetter, IHasDescriptionGetter
{
    /// <summary>
    /// The description of the record
    /// </summary>
    new ITranslatedStringGetter? Description { get; }
}
