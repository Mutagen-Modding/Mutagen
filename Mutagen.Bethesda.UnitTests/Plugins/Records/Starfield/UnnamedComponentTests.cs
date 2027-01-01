using Mutagen.Bethesda.Plugins.Binary.Headers;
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

public class UnnamedComponentTests
{
    private static readonly GameConstants Constants = GameConstants.Starfield;

    // A component whose name is empty, between two named ones.
    private static readonly (string Type, byte[] Content)[] Components =
    {
        ("BFCB", Str("BGSAnimationGraph_Component")),
        ("ANAM", Str("Graph.agx")),
        ("BFCE", Array.Empty<byte>()),
        ("BFCB", Str("")),
        ("BFCE", Array.Empty<byte>()),
        ("BFCB", Str("BGSScannable")),
        ("BFCE", Array.Empty<byte>()),
    };

    private static byte[] ArmaBytes() => Record(Constants, "ARMA",
    [
        ("EDID", Str("TestArma")),
        .. Components,
        ("DNAM", new byte[13]),
        ("MOD2", Str("male.nif")),
    ]);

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

    private static void ShouldHoldTheComponents(byte[] bytes)
    {
        var written = Constants.MajorRecord(bytes).EnumerateSubrecords().Skip(1).Take(Components.Length)
            .Select(s => $"{s.RecordType.Type} {Convert.ToHexString(s.Content.ToArray())}");
        written.ShouldBe(Components.Select(c => $"{c.Type} {Convert.ToHexString(c.Content)}"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsTheComponentsAndWhatFollows(bool overlay)
    {
        var arma = Read(ArmaBytes(), overlay);

        arma.Components.Count.ShouldBe(3);
        arma.Components[0].ShouldBeAssignableTo<IAnimationGraphComponentGetter>()!.ANAM.ShouldBe("Graph.agx");
        arma.Components[2].ShouldBeAssignableTo<IScannableComponentGetter>();
        arma.WorldModel!.Male!.File!.GivenPath.ShouldBe("male.nif");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WritesTheComponentsBack(bool overlay)
    {
        ShouldHoldTheComponents(Write(Read(ArmaBytes(), overlay)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CopiesTheComponents(bool overlay)
    {
        ShouldHoldTheComponents(Write(Read(ArmaBytes(), overlay).DeepCopy()));
    }
}
