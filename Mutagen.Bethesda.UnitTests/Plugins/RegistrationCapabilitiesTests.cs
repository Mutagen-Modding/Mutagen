using System.Reflection;
using Loqui;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Internals;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins;

// Core used to look these members up by name. Each test finds the types that have the member
// and checks that their registrations implement the capability Core now reads instead.
public class RegistrationCapabilitiesTests
{
    private const BindingFlags DeclaredStatic = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static TheoryData<GameCategory> Games => new(Enum.GetValues<GameCategory>());

    [Theory]
    [MemberData(nameof(Games))]
    public void RegistrationsWithTriggeringRecordTypeImplementTheCapability(GameCategory category)
    {
        var registrations = TypesOf(category)
            .Where(t => t.GetField(Constants.TriggeringRecordTypeMember, DeclaredStatic) != null)
            .ToArray();

        registrations.ShouldNotBeEmpty();
        registrations.Where(t => !t.IsAssignableTo(typeof(ITriggeringRecordRegistration))).ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void ClassesWithGrupRecordTypeHaveRegistrationsThatImplementTheCapability(GameCategory category)
    {
        var classes = TypesOf(category)
            .Where(t => t.GetField(Constants.GrupRecordTypeMember, DeclaredStatic) != null)
            .ToArray();

        classes.ShouldNotBeEmpty();
        classes.Where(t => LoquiRegistration.GetRegister(t) is not IGrupRecordRegistration).ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void InstantiableMajorRecordsHaveRegistrationsThatImplementTheCapability(GameCategory category)
    {
        var records = TypesOf(category)
            .Where(t => !t.IsAbstract
                        && t.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, [typeof(FormKey), typeof(GameRelease)]) != null)
            .ToArray();

        records.ShouldNotBeEmpty();
        records.Where(t => LoquiRegistration.GetRegister(t) is not IMajorRecordInstantiator).ShouldBeEmpty();
    }

    private static Type[] TypesOf(GameCategory category)
    {
        return GameRuntime.Modules.Single(m => m.Category == category).GetType().Assembly.GetTypes();
    }
}
