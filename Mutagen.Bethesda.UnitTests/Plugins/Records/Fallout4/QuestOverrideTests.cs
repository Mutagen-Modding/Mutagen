using Mutagen.Bethesda.Fallout4;
using Mutagen.Bethesda.Plugins;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Fallout4;

public class QuestOverrideTests
{
    private static readonly ModKey MasterKey = ModKey.FromFileName("Master.esm");
    private static readonly ModKey PluginKey = ModKey.FromFileName("Plugin.esp");

    private static Quest MakeQuest(Fallout4Mod mod)
    {
        var quest = mod.Quests.AddNew("TestQuest");
        quest.DialogConditions.Add(new ConditionFloat
        {
            Data = new FunctionConditionData { Function = Condition.Function.GetLevel },
            ComparisonValue = 1
        });
        quest.DialogTopics.Add(new DialogTopic(mod.GetNextFormKey(), Fallout4Release.Fallout4));
        quest.DialogTopics.Add(new DialogTopic(mod.GetNextFormKey(), Fallout4Release.Fallout4));
        return quest;
    }

    [Fact]
    public void GroupOverrideKeepsDialogConditions()
    {
        var quest = MakeQuest(new Fallout4Mod(MasterKey, Fallout4Release.Fallout4));
        var plugin = new Fallout4Mod(PluginKey, Fallout4Release.Fallout4);

        var over = plugin.Quests.GetOrAddAsOverride(quest);

        over.DialogConditions.ShouldBe(quest.DialogConditions);
    }

    [Fact]
    public void ContextOverrideKeepsDialogConditions()
    {
        var master = new Fallout4Mod(MasterKey, Fallout4Release.Fallout4);
        var quest = MakeQuest(master);
        var plugin = new Fallout4Mod(PluginKey, Fallout4Release.Fallout4);

        var over = master.ToImmutableLinkCache()
            .ResolveContext<IQuest, IQuestGetter>(quest.FormKey)
            .GetOrAddAsOverride(plugin);

        over.DialogConditions.ShouldBe(quest.DialogConditions);
    }

    [Fact]
    public void OverrideLeavesOutDialogTopics()
    {
        var quest = MakeQuest(new Fallout4Mod(MasterKey, Fallout4Release.Fallout4));
        var plugin = new Fallout4Mod(PluginKey, Fallout4Release.Fallout4);

        plugin.Quests.GetOrAddAsOverride(quest).DialogTopics.ShouldBeEmpty();
    }

    [Fact]
    public void TopicOverrideBringsOnlyThatTopic()
    {
        var master = new Fallout4Mod(MasterKey, Fallout4Release.Fallout4);
        var quest = MakeQuest(master);
        var topic = quest.DialogTopics[0];
        var plugin = new Fallout4Mod(PluginKey, Fallout4Release.Fallout4);

        master.ToImmutableLinkCache()
            .ResolveContext<IDialogTopic, IDialogTopicGetter>(topic.FormKey)
            .GetOrAddAsOverride(plugin);

        var parent = plugin.Quests.ShouldHaveSingleItem();
        parent.DialogConditions.ShouldBe(quest.DialogConditions);
        parent.DialogTopics.ShouldHaveSingleItem().FormKey.ShouldBe(topic.FormKey);
    }
}
