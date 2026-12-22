using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;
using Mutagen.Bethesda.Plugins.Masters;
using Mutagen.Bethesda.Plugins.Meta;
using Mutagen.Bethesda.Starfield;
using Shouldly;
using Xunit;
using static Mutagen.Bethesda.UnitTests.Plugins.Records.RawRecordBytes;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Starfield;

public class ObjectAttachmentComponentTests
{
    private static readonly GameConstants Constants = GameConstants.Starfield;

    // Only the header of a reflection block. Mutagen keeps the block as raw bytes.
    private static readonly byte[] Reflection = { 0x42, 0x45, 0x54, 0x48, 8, 0, 0, 0, 4, 0, 0, 0, 1, 0, 0, 0 };

    private static byte[] ArmaBytes() => Record(Constants, "ARMA",
        ("EDID", Str("TestArma")),
        ("BFCB", Str("ObjectAttachmentFormComponent")),
        ("REFL", Reflection),
        ("BFCE", Array.Empty<byte>()),
        ("BFCB", Str("BGSScannable")),
        ("BFCE", Array.Empty<byte>()),
        ("DNAM", new byte[13]),
        ("MOD2", Str("male.nif")));

    private static IArmorAddonGetter Read(byte[] bytes, bool overlay)
    {
        var meta = Meta(Constants);
        return overlay
            ? ArmorAddonBinaryOverlay.ArmorAddonFactory(new OverlayStream(bytes, meta), new BinaryOverlayFactoryPackage(meta))
            : ArmorAddon.CreateFromBinary(new MutagenFrame(new MutagenMemoryReadStream(bytes, meta)));
    }

    private static byte[] Write(IArmorAddonGetter record)
    {
        var masters = new MasterReferenceCollection(TestModKey);
        var bundle = new WritingBundle(Constants)
        {
            MasterReferences = masters,
            SeparatedMasterPackage = SeparatedMasterPackage.NotSeparate(masters),
        };
        var memStream = new MemoryStream();
        using (var writer = new MutagenWriter(memStream, bundle, dispose: false))
        {
            record.WriteToBinary(writer);
        }
        return memStream.ToArray();
    }

    private static void ShouldHoldTheComponents(IArmorAddonGetter arma)
    {
        arma.Components.Count.ShouldBe(2);
        var attachment = arma.Components[0].ShouldBeAssignableTo<IObjectAttachmentFormComponentGetter>();
        attachment!.REFL.ShouldNotBeNull().ToArray().ShouldBe(Reflection);
        arma.Components[1].ShouldBeAssignableTo<IScannableComponentGetter>();
        arma.WorldModel!.Male!.File!.GivenPath.ShouldBe("male.nif");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsTheComponentAndWhatFollows(bool overlay)
    {
        ShouldHoldTheComponents(Read(ArmaBytes(), overlay));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WritesTheComponentBack(bool overlay)
    {
        var rewritten = Write(Read(ArmaBytes(), overlay));

        SubrecordTypes(Constants, rewritten).Take(6).ShouldBe(["EDID", "BFCB", "REFL", "BFCE", "BFCB", "BFCE"]);
        ShouldHoldTheComponents(Read(rewritten, overlay));
    }
}
