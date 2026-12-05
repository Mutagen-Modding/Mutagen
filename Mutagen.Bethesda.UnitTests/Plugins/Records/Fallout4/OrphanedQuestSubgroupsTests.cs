using System.Buffers.Binary;
using Mutagen.Bethesda.Fallout4;
using Mutagen.Bethesda.Plugins;
using Shouldly;
using Xunit;
using TempFile = Noggog.IO.TempFile;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Fallout4;

// A plugin can carry a quest's subgroup without the quest record itself.
// Both readers rebuild the quest from the subgroup alone.
public class OrphanedQuestSubgroupsTests
{
    private const int HeaderLength = 24;

    [Fact]
    public void BinaryReadsQuestFromOrphanedSubgroup()
    {
        using var tmp = new TempFile(extraDirectoryPaths: TestPathing.TempFolderPath, suffix: ".esp");
        var path = WriteModWithOrphanedQuestSubgroup(tmp, out var questKey, out var topicKey);

        var mod = Fallout4Mod.CreateFromBinary(path, Fallout4Release.Fallout4);

        var quest = mod.Quests.Records.ShouldHaveSingleItem();
        quest.FormKey.ShouldBe(questKey);
        quest.DialogTopics.ShouldHaveSingleItem().FormKey.ShouldBe(topicKey);
    }

    [Fact]
    public void BinaryOverlayReadsQuestFromOrphanedSubgroup()
    {
        using var tmp = new TempFile(extraDirectoryPaths: TestPathing.TempFolderPath, suffix: ".esp");
        var path = WriteModWithOrphanedQuestSubgroup(tmp, out var questKey, out var topicKey);

        using var mod = Fallout4Mod.CreateFromBinaryOverlay(path, Fallout4Release.Fallout4);

        var quest = mod.Quests.Records.ShouldHaveSingleItem();
        quest.FormKey.ShouldBe(questKey);
        quest.DialogTopics.ShouldHaveSingleItem().FormKey.ShouldBe(topicKey);
    }

    private static ModPath WriteModWithOrphanedQuestSubgroup(TempFile tmp, out FormKey questKey, out FormKey topicKey)
    {
        var mod = new Fallout4Mod(ModKey.FromNameAndExtension("OrphanedQuestSubgroups.esp"), Fallout4Release.Fallout4);
        var quest = mod.Quests.AddNew();
        var topic = new DialogTopic(mod.GetNextFormKey(), Fallout4Release.Fallout4);
        quest.DialogTopics.Add(topic);
        questKey = quest.FormKey;
        topicKey = topic.FormKey;

        var path = new ModPath(mod.ModKey, tmp.File.Path);
        mod.BeginWrite
            .ToPath(path)
            .WithNoLoadOrder()
            .NoModKeySync()
            .Write();

        File.WriteAllBytes(path.Path, RemoveFirstQuestRecord(File.ReadAllBytes(path.Path)));
        return path;
    }

    // Cuts the QUST record out of the top-level QUST group, leaving its subgroup behind.
    private static byte[] RemoveFirstQuestRecord(byte[] plugin)
    {
        var groupPos = HeaderLength + ContentLength(plugin, 0);
        while (!IsRecordType(plugin, groupPos + 8, "QUST"))
        {
            groupPos += BinaryPrimitives.ReadInt32LittleEndian(plugin.AsSpan(groupPos + 4));
        }

        var questPos = groupPos + HeaderLength;
        IsRecordType(plugin, questPos, "QUST").ShouldBeTrue();
        var questLength = HeaderLength + ContentLength(plugin, questPos);

        var stripped = plugin.Take(questPos).Concat(plugin.Skip(questPos + questLength)).ToArray();
        var groupLength = BinaryPrimitives.ReadInt32LittleEndian(stripped.AsSpan(groupPos + 4));
        BinaryPrimitives.WriteInt32LittleEndian(stripped.AsSpan(groupPos + 4), groupLength - questLength);
        return stripped;
    }

    private static int ContentLength(byte[] plugin, int recordPos) => BinaryPrimitives.ReadInt32LittleEndian(plugin.AsSpan(recordPos + 4));

    private static bool IsRecordType(byte[] plugin, int pos, string type) => plugin.AsSpan(pos, 4).SequenceEqual(type.Select(c => (byte)c).ToArray());
}
