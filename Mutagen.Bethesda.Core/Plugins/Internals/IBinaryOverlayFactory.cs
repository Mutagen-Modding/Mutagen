using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;

namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration that wraps binary in a lazy overlay of its object's getter.
/// </summary>
internal interface IBinaryOverlayFactory<T>
{
    T CreateBinaryOverlay(OverlayStream stream, BinaryOverlayFactoryPackage package, TypedParseParams translationParams);
}
