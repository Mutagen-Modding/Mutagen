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

public class ScenePlayerDialogueChoiceTests
{
    private static readonly GameConstants Constants = GameConstants.Starfield;

    private static readonly byte[] Paqo = { 1, 2, 3, 4 };

    // A player dialogue action with two choices. Only the first one has PAQO.
    private static byte[] SceneBytes() => Record(Constants, "SCEN",
        ("EDID", Str("TestScene")),
        ("ANAM", new byte[] { 3, 0 }),
        ("NAM0", Str("")),
        ("ALID", U32(1)),
        ("INAM", U32(1)),
        ("SNAM", U32(0)),
        ("ENAM", U32(0)),
        ("DTGT", U32(1)),
        ("ESCE", U32(0x801)),
        ("PAPN", Str("Phase")),
        ("PAQO", Paqo),
        ("ESCS", U32(0x802)),
        ("ESCE", U32(0x803)),
        ("ESCS", U32(0x804)),
        ("ANAM", Array.Empty<byte>()),
        ("INAM", U32(7)));

    private static ISceneGetter Read(byte[] bytes, bool overlay)
    {
        var meta = Meta(Constants);
        return overlay
            ? SceneBinaryOverlay.SceneFactory(new OverlayStream(bytes, meta), new BinaryOverlayFactoryPackage(meta))
            : Scene.CreateFromBinary(new MutagenFrame(new MutagenMemoryReadStream(bytes, meta)));
    }

    private static byte[] Write(ISceneGetter record)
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

    private static void ShouldHoldTheChoices(ISceneGetter scene)
    {
        var action = scene.Actions.ShouldHaveSingleItem().ShouldBeAssignableTo<IPlayerDialogueSceneActionGetter>();
        action!.DialogueList.Count.ShouldBe(2);
        action.DialogueList[0].PlayerChoice.FormKey.ID.ShouldBe(0x801u);
        action.DialogueList[0].PAPN.ShouldBe("Phase");
        action.DialogueList[0].PAQO.ShouldNotBeNull().ToArray().ShouldBe(Paqo);
        action.DialogueList[0].NpcResponse.FormKey.ID.ShouldBe(0x802u);
        action.DialogueList[1].PlayerChoice.FormKey.ID.ShouldBe(0x803u);
        action.DialogueList[1].PAQO.ShouldBeNull();
        action.DialogueList[1].NpcResponse.FormKey.ID.ShouldBe(0x804u);
        scene.LastActionIndex.ShouldBe(7u);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsPaqoAndWhatFollows(bool overlay)
    {
        ShouldHoldTheChoices(Read(SceneBytes(), overlay));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WritesPaqoBackInPlace(bool overlay)
    {
        var rewritten = Write(Read(SceneBytes(), overlay));

        SubrecordTypes(Constants, rewritten).SkipWhile(t => t != "ESCE")
            .ShouldBe(["ESCE", "PAPN", "PAQO", "ESCS", "ESCE", "ESCS", "ANAM", "INAM"]);
        ShouldHoldTheChoices(Read(rewritten, overlay));
    }
}
