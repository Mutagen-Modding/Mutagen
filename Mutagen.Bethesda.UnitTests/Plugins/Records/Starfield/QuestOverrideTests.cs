using Mutagen.Bethesda.Starfield;
using Mutagen.Bethesda.Plugins;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Starfield;

public class QuestOverrideTests
{
    private static readonly ModKey MasterKey = ModKey.FromFileName("Master.esm");
    private static readonly ModKey PluginKey = ModKey.FromFileName("Plugin.esp");

    private static Quest MakeQuest(StarfieldMod mod)
    {
        var quest = mod.Quests.AddNew("TestQuest");
        quest.DialogConditions.Add(new ConditionFloat
        {
            Data = new GetLevelConditionData(),
            ComparisonValue = 1
        });
        quest.DialogTopics.Add(new DialogTopic(mod.GetNextFormKey(), StarfieldRelease.Starfield));
        quest.DialogTopics.Add(new DialogTopic(mod.GetNextFormKey(), StarfieldRelease.Starfield));
        return quest;
    }

    [Fact]
    public void GroupOverrideKeepsDialogConditions()
    {
        var quest = MakeQuest(new StarfieldMod(MasterKey, StarfieldRelease.Starfield));
        var plugin = new StarfieldMod(PluginKey, StarfieldRelease.Starfield);

        var over = plugin.Quests.GetOrAddAsOverride(quest);

        over.DialogConditions.ShouldBe(quest.DialogConditions);
    }

    [Fact]
    public void ContextOverrideKeepsDialogConditions()
    {
        var master = new StarfieldMod(MasterKey, StarfieldRelease.Starfield);
        var quest = MakeQuest(master);
        var plugin = new StarfieldMod(PluginKey, StarfieldRelease.Starfield);

        var over = master.ToImmutableLinkCache()
            .ResolveContext<IQuest, IQuestGetter>(quest.FormKey)
            .GetOrAddAsOverride(plugin);

        over.DialogConditions.ShouldBe(quest.DialogConditions);
    }

    [Fact]
    public void OverrideLeavesOutDialogTopics()
    {
        var quest = MakeQuest(new StarfieldMod(MasterKey, StarfieldRelease.Starfield));
        var plugin = new StarfieldMod(PluginKey, StarfieldRelease.Starfield);

        plugin.Quests.GetOrAddAsOverride(quest).DialogTopics.ShouldBeEmpty();
    }

    [Fact]
    public void TopicOverrideBringsOnlyThatTopic()
    {
        var master = new StarfieldMod(MasterKey, StarfieldRelease.Starfield);
        var quest = MakeQuest(master);
        var topic = quest.DialogTopics[0];
        var plugin = new StarfieldMod(PluginKey, StarfieldRelease.Starfield);

        master.ToImmutableLinkCache()
            .ResolveContext<IDialogTopic, IDialogTopicGetter>(topic.FormKey)
            .GetOrAddAsOverride(plugin);

        var parent = plugin.Quests.ShouldHaveSingleItem();
        parent.DialogConditions.ShouldBe(quest.DialogConditions);
        parent.DialogTopics.ShouldHaveSingleItem().FormKey.ShouldBe(topic.FormKey);
    }
}
