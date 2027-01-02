using Mutagen.Bethesda.Plugins.Binary.Headers;
using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Masters;
using Mutagen.Bethesda.Plugins.Meta;
using Mutagen.Bethesda.Starfield;
using Shouldly;
using Xunit;
using static Mutagen.Bethesda.UnitTests.Plugins.Records.RawRecordBytes;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Starfield;

public class TraversalReferenceFlagsTests
{
    private static readonly GameConstants Constants = GameConstants.Starfield;

    private const uint TraversalRecord = 0x807;

    private static byte[] Floats(params float[] values) => values.SelectMany(BitConverter.GetBytes).ToArray();

    // Bit 0x4 of the flags means no traversal FormID follows
    private static byte[] Entry(uint flags) =>
    [
        .. U32(0x11111111), .. Floats(1, 2, 3), .. Floats(4, 5, 6), .. Floats(7, 8, 9),
        .. U32(flags), .. (flags & 4) == 0 ? U32(TraversalRecord) : [], .. new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 },
    ];

    private static byte[] PlacedObjectBytes(uint flags) => Record(Constants, "REFR",
        ("XTV2", [.. Entry(flags), .. Entry(0)]));

    private static IPlacedObjectGetter Read(byte[] bytes, bool overlay)
    {
        var meta = Meta(Constants);
        return overlay
            ? PlacedObjectBinaryOverlay.PlacedObjectFactory(
                new OverlayStream(bytes, meta), new BinaryOverlayFactoryPackage(meta))
            : PlacedObject.CreateFromBinary(new MutagenFrame(new MutagenMemoryReadStream(bytes, meta)));
    }

    // The XTV2 subrecord of the written record
    private static byte[] WrittenTraversals(IPlacedObjectGetter record)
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
        return Constants.MajorRecord(memStream.ToArray())
            .EnumerateSubrecords()
            .Single(x => x.RecordType.Type == "XTV2")
            .Content
            .ToArray();
    }

    [Theory]
    [InlineData(0u, false)]
    [InlineData(0u, true)]
    [InlineData(1u, false)]
    [InlineData(1u, true)]
    [InlineData(2u, false)]
    [InlineData(2u, true)]
    [InlineData(4u, false)]
    [InlineData(4u, true)]
    [InlineData(5u, false)]
    [InlineData(5u, true)]
    public void WritesTheSameBytes(uint flags, bool overlay)
    {
        byte[] expected = [.. Entry(flags), .. Entry(0)];

        WrittenTraversals(Read(PlacedObjectBytes(flags), overlay)).ShouldBe(expected);
        WrittenTraversals(Read(PlacedObjectBytes(flags), overlay).DeepCopy()).ShouldBe(expected);
    }

    [Theory]
    [InlineData(1u, false)]
    [InlineData(1u, true)]
    [InlineData(5u, false)]
    [InlineData(5u, true)]
    public void ReadsTheFlags(uint flags, bool overlay)
    {
        var traversals = Read(PlacedObjectBytes(flags), overlay).Traversals!;

        traversals.Count.ShouldBe(2);
        traversals[0].Flags.ShouldBe((TraversalReference.Flag)flags);
        traversals[0].Traversal.IsNull.ShouldBe((flags & 4) != 0);
        traversals[0].Unknown.ToArray().ShouldBe(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
    }

    [Theory]
    [InlineData(1u)]
    [InlineData(2u)]
    [InlineData(4u)]
    [InlineData(5u)]
    public void NoTraversalBitFollowsAnEditedTraversal(uint flags)
    {
        var record = Read(PlacedObjectBytes(flags), overlay: false).DeepCopy();
        var traversals = record.Traversals!;

        traversals[0].Traversal.SetTo(traversals[1].Traversal.FormKey);
        WrittenTraversals(record).ShouldBe([.. Entry(flags & ~4u), .. Entry(0)]);

        traversals[0].Traversal.SetToNull();
        WrittenTraversals(record).ShouldBe([.. Entry(flags | 4), .. Entry(0)]);
    }
}
