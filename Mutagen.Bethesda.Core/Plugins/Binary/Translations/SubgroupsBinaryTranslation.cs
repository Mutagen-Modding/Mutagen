using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using Mutagen.Bethesda.Plugins.Binary.Headers;
using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Internals;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Plugins.Utility;
using Noggog;

namespace Mutagen.Bethesda.Plugins.Binary.Translations;

internal sealed class SubgroupsBinaryTranslation<T>
    where T : IMajorRecordGetter
{
    // Records without the capability never have orphaned subgroups, so null is expected here.
    private static readonly ISubgroupRegistration? Subgroups =
        RegistrationCapability.TryGet<ISubgroupRegistration, T>(out var subgroups) ? subgroups : null;

    public static bool TryReadOrphanedSubgroups(MutagenFrame frame, [MaybeNullWhen(false)] out T record)
    {
        if (Subgroups == null
            || !frame.TryGetGroupHeader(out var group)
            || !Subgroups.SubgroupTypes.Contains(group.GroupType))
        {
            record = default;
            return false;
        }
        var fk = FormKeyBinaryTranslation.Instance.Parse(group.ContainedRecordTypeData, frame.MetaData.MasterReferences);
        record = MajorRecordInstantiator<T>.Activator(fk, frame.MetaData.Constants.Release);
        Subgroups.ParseSubgroups(frame, (IMajorRecord)record);
        return true;
    }

    public static bool TryReadOrphanedSubgroupWrappers(ReadOnlyMemorySlice<byte> sourceBytes, BinaryOverlayFactoryPackage package, [MaybeNullWhen(false)] out T record)
    {
        if (Subgroups == null
            || !package.MetaData.Constants.TryGroup(sourceBytes, out var group)
            || !Subgroups.SubgroupTypes.Contains(group.GroupType))
        {
            record = default;
            return false;
        }

        // ToDo
        // Avoid array copy by using MemoryPair
        var formId = new FormID(BinaryPrimitives.ReadUInt32LittleEndian(group.ContainedRecordTypeData));
        byte[] bytes = new byte[package.MetaData.Constants.MajorConstants.HeaderLength + group.TotalLength];
        MajorRecordHeaderWritable majorWritable = new MajorRecordHeaderWritable(package.MetaData, bytes);
        majorWritable.FormID = formId;
        majorWritable.FormVersion = package.MetaData.Constants.DefaultFormVersion!.Value;
        group.HeaderAndContentData.Span.CopyTo(bytes.AsSpan().Slice(majorWritable.HeaderLength));
        record = LoquiBinaryOverlayTranslation<T>.Create(new OverlayStream(bytes, package.MetaData), package, recordTypeConverter: null);
        return true;
    }
}