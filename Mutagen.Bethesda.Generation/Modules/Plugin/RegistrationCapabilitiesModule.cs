using Loqui;
using Loqui.Generation;
using Mutagen.Bethesda.Generation.Modules.Binary;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;
using Mutagen.Bethesda.Plugins.Internals;
using Mutagen.Bethesda.Plugins.Records;
using Noggog.StructuredStrings;
using Noggog.StructuredStrings.CSharp;
using ObjectType = Mutagen.Bethesda.Plugins.Meta.ObjectType;

namespace Mutagen.Bethesda.Generation.Modules.Plugin;

/// <summary>
/// Generates the capability interfaces that each registration implements, so Core can query them without reflection.
/// </summary>
public class RegistrationCapabilitiesModule : GenerationModule
{
    // Loqui offers no hook to add interfaces to the registration it writes,
    // so a second partial declaration next to it carries them.
    public override async Task GenerateInVoid(ObjectGeneration obj, StructuredStringBuilder sb)
    {
        await base.GenerateInVoid(obj, sb);
        if (obj.ProtoGen.Protocol.Namespace == "Bethesda") return;
        var capabilities = await GetCapabilities(obj);
        if (capabilities.Count == 0) return;

        using (sb.Namespace(obj.Namespace, fileScoped: false))
        {
            using (var c = sb.Class(obj.RegistrationName))
            {
                c.AccessModifier = AccessModifier.Internal;
                c.Partial = true;
                foreach (var capability in capabilities)
                {
                    c.Interfaces.Add(capability.Interface);
                }
            }
            using (sb.CurlyBrace())
            {
                foreach (var capability in capabilities)
                {
                    foreach (var member in capability.Members)
                    {
                        sb.AppendLine(member);
                    }
                }
            }
        }
        sb.AppendLine();
    }

    private record Capability(string Interface, IReadOnlyList<string> Members);

    private static async Task<List<Capability>> GetCapabilities(ObjectGeneration obj)
    {
        var capabilities = new List<Capability>();
        if (await obj.IsSingleTriggerSource())
        {
            capabilities.Add(new(
                nameof(ITriggeringRecordRegistration),
                [$"{nameof(RecordType)} {nameof(ITriggeringRecordRegistration)}.{nameof(ITriggeringRecordRegistration.TriggeringRecordType)} => {Plugins.Internals.Constants.TriggeringRecordTypeMember};"]));
        }
        if (await HasGrupRecordType(obj))
        {
            capabilities.Add(new(
                nameof(IGrupRecordRegistration),
                [$"{nameof(RecordType)} {nameof(IGrupRecordRegistration)}.{nameof(IGrupRecordRegistration.GrupRecordType)} => {obj.Name}.{Plugins.Internals.Constants.GrupRecordTypeMember};"]));
        }
        if (!obj.Abstract && await obj.IsMajorRecord())
        {
            var data = obj.GetObjectData();
            var releaseArg = data.HasMultipleReleases ? $", release.To{data.GameCategory}Release()" : string.Empty;
            capabilities.Add(new(
                nameof(IMajorRecordInstantiator),
                [$"{nameof(IMajorRecord)} {nameof(IMajorRecordInstantiator)}.{nameof(IMajorRecordInstantiator.Instantiate)}({nameof(FormKey)} formKey, {nameof(GameRelease)} release) => new {obj.Name}(formKey{releaseArg});"]));
        }
        // Abstract objects with a hand-written factory implement it by hand. Generic registrations are
        // emitted by Loqui without being partial, and generic objects are only ever created directly.
        if (!obj.Abstract && obj.GetObjectType() != ObjectType.Mod && obj.Generics.Count == 0)
        {
            var binaryFactory = $"{nameof(IBinaryFactory<>)}<{obj.Name}>";
            capabilities.Add(new(
                binaryFactory,
                [$"{obj.Name} {binaryFactory}.CreateFromBinary({nameof(MutagenFrame)} frame, {nameof(TypedParseParams)} translationParams) => {obj.Name}.CreateFromBinary(frame, translationParams);"]));
        }
        if (HasBinaryOverlayFactory(obj))
        {
            var getter = obj.Interface(getter: true);
            var overlayFactory = $"{nameof(IBinaryOverlayFactory<>)}<{getter}>";
            capabilities.Add(new(
                overlayFactory,
                [$"{getter} {overlayFactory}.CreateBinaryOverlay({nameof(OverlayStream)} stream, {nameof(BinaryOverlayFactoryPackage)} package, {nameof(TypedParseParams)} translationParams) => {obj.Name}BinaryOverlay.{obj.Name}Factory(stream, package, translationParams);"]));
        }
        // Only partial forms can appear as subgroups without their record.
        if (obj.GetObjectData().PartialForm && SubgroupsModule.HasSubgroups(obj) && await obj.IsMajorRecord())
        {
            capabilities.Add(new(
                nameof(ISubgroupRegistration),
                [
                    $"IReadOnlyCollection<int> {nameof(ISubgroupRegistration)}.{nameof(ISubgroupRegistration.SubgroupTypes)} => {Plugins.Internals.Constants.SubgroupsMember};",
                    $"void {nameof(ISubgroupRegistration)}.{nameof(ISubgroupRegistration.ParseSubgroups)}({nameof(MutagenFrame)} frame, {nameof(IMajorRecord)} record) => {obj.Name}BinaryCreateTranslation.ParseSubgroupsLogic(frame, ({obj.GetTypeName(LoquiInterfaceType.ISetter)})record);",
                ]));
        }
        return capabilities;
    }

    // Mirrors when PluginTranslationModule generates a {Name}Factory(OverlayStream, BinaryOverlayFactoryPackage, TypedParseParams).
    // Variable length structs take an extra finalPos. Objects whose factory is hand-written, abstract ones and those
    // that opt out of the generated ctor, implement the capability by hand.
    private static bool HasBinaryOverlayFactory(ObjectGeneration obj)
    {
        var data = obj.GetObjectData();
        return !obj.Abstract
               && obj.GetObjectType() != ObjectType.Mod
               && obj.Generics.Count == 0
               && data.BinaryOverlay == BinaryGenerationType.Normal
               && data.BinaryOverlayGenerateCtor
               && !obj.IsVariableLengthStruct();
    }

    // Mirrors where TriggeringRecordModule puts the static GrupRecordType on the class.
    private static async Task<bool> HasGrupRecordType(ObjectGeneration obj)
    {
        if (obj.GetObjectType() == ObjectType.Group)
        {
            return (await obj.GetGroupLoquiType()).GenericDef == null;
        }
        return obj.GetObjectType() != ObjectType.Mod
               && obj.GetObjectType() != ObjectType.Subrecord
               && await obj.IsSingleTriggerSource();
    }
}
