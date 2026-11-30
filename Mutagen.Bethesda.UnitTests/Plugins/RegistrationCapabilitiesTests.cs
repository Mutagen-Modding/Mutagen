using System.Reflection;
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

    private static Type[] TypesOf(GameCategory category)
    {
        return GameRuntime.Modules.Single(m => m.Category == category).GetType().Assembly.GetTypes();
    }
}
