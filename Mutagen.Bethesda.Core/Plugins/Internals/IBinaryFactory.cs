using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;

namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration that reads its object from binary.
/// </summary>
internal interface IBinaryFactory<T>
{
    T CreateFromBinary(MutagenFrame frame, TypedParseParams translationParams);
}
