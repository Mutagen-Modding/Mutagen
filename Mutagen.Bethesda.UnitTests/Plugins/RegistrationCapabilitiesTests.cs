using System.Reflection;
using Loqui;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;
using Mutagen.Bethesda.Plugins.Internals;
using Mutagen.Bethesda.Plugins.Records;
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

    // MajorRecordInstantiator accepts any registered concrete major record type.
    [Theory]
    [MemberData(nameof(Games))]
    public void ConcreteMajorRecordRegistrationsImplementTheInstantiator(GameCategory category)
    {
        Warmup.Init();
        var assembly = AssemblyOf(category);
        var registrations = LoquiRegistration.StaticRegister.Registrations
            .Where(r => r.ClassType.Assembly == assembly
                        && !r.ClassType.IsAbstract
                        && r.ClassType.IsAssignableTo(typeof(IMajorRecord)))
            .ToArray();

        registrations.ShouldNotBeEmpty();
        registrations
            .Where(r => r is not IMajorRecordInstantiator)
            .Select(r => r.ClassType)
            .ShouldBeEmpty();
    }

    // Generic objects are left out: Loqui emits their registrations without partial, and they are always created directly.
    [Theory]
    [MemberData(nameof(Games))]
    public void ObjectsWithBinaryFactoryHaveRegistrationsThatImplementTheCapability(GameCategory category)
    {
        var objects = TypesOf(category)
            .Where(t => !t.ContainsGenericParameters
                        && t.GetMethod("CreateFromBinary", DeclaredStatic, [typeof(MutagenFrame), typeof(TypedParseParams)])?.ReturnType == t)
            .ToArray();

        objects.ShouldNotBeEmpty();
        objects.Where(t => !typeof(IBinaryFactory<>).MakeGenericType(t).IsInstanceOfType(LoquiRegistration.GetRegister(t))).ShouldBeEmpty();
    }

    // Only objects with a {Name}BinaryOverlay class carrying a {Name}Factory of the shape Core calls count.
    [Theory]
    [MemberData(nameof(Games))]
    public void ObjectsWithBinaryOverlayFactoryHaveRegistrationsThatImplementTheCapability(GameCategory category)
    {
        var types = TypesOf(category);
        var registrations = types
            .Where(t => t.Name.EndsWith("BinaryOverlay") && !t.ContainsGenericParameters)
            .Where(t => t.GetMethod(t.Name.Replace("BinaryOverlay", "Factory"), DeclaredStatic, [typeof(OverlayStream), typeof(BinaryOverlayFactoryPackage), typeof(TypedParseParams)]) != null)
            .Select(t => LoquiRegistration.GetRegister(t))
            .ToArray();

        registrations.ShouldNotBeEmpty();
        registrations
            .Where(r => !typeof(IBinaryOverlayFactory<>).MakeGenericType(r.GetterType).IsInstanceOfType(r))
            .Select(r => r.ClassType)
            .ShouldBeEmpty();
    }

    // Orphaned subgroups are only read for partial forms that list subgroup types.
    [Theory]
    [MemberData(nameof(Games))]
    public void PartialFormRegistrationsWithSubgroupsImplementTheCapability(GameCategory category)
    {
        var types = TypesOf(category);
        var registrationsWithSubgroups = types
            .Where(t => t.GetProperty(Constants.PartialFormMember, DeclaredStatic) != null
                        && t.GetProperty(Constants.SubgroupsMember, DeclaredStatic) != null);

        types.Where(t => t.IsAssignableTo(typeof(ISubgroupRegistration))).ShouldBe(registrationsWithSubgroups, ignoreOrder: true);
    }

    private static Type[] TypesOf(GameCategory category)
    {
        return AssemblyOf(category).GetTypes();
    }

    private static Assembly AssemblyOf(GameCategory category)
    {
        return GameRuntime.Modules.Single(m => m.Category == category).GetType().Assembly;
    }
}
