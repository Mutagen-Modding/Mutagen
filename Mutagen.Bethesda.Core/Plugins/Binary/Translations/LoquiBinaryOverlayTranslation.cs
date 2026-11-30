using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Internals;

namespace Mutagen.Bethesda.Plugins.Binary.Translations;

internal sealed class LoquiBinaryOverlayTranslation<T>
{
    public delegate T CreateFunc(
        OverlayStream stream,
        BinaryOverlayFactoryPackage package,
        RecordTypeConverter? recordTypeConverter);
    public static readonly CreateFunc Create = GetCreateFunc();

    private static CreateFunc GetCreateFunc()
    {
        var factory = RegistrationCapability.Get<IBinaryOverlayFactory<T>>(typeof(T));
        return (stream, package, recordTypeConverter) => factory.CreateBinaryOverlay(stream, package, recordTypeConverter);
    }
}