using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Overlay;
using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;
using Mutagen.Bethesda.Starfield.Internals;
using Noggog;

namespace Mutagen.Bethesda.Starfield;

partial class Package
{
    public enum Types
    {
        Package = 18,
        PackageTemplate = 19
    }

    [Flags]
    public enum Flag : uint
    {
        OffersServices = 0x0000_0001,
        MustComplete = 0x0000_0004,
        MaintainSpeedAtGoal = 0x0000_0008,
        TreatAsPlayerFollower = 0x0000_0010,
        UnlockDoorsAtPackageStart = 0x0000_0040,
        UnlockDoorsAtPackageEnd = 0x0000_0080,
        RequestBlockIdles = 0x0000_0100,
        ContinueIfPcNear = 0x0000_0200,
        OncePerDay = 0x0000_0400,
        SkipLoadIntoFurniture = 0x0000_1000,
        PreferredSpeed = 0x0000_2000,
        AlwaysSneak = 0x0002_0000,
        AllowSwimming = 0x0004_0000,
        IgnoreCombat = 0x0010_0000,
        WeaponsUnequipped = 0x0020_0000,
        WeaponDrawn = 0x0080_0000,
        NoCombatAlert = 0x0800_0000,
        WearSleepOutfit = 2000_0000
    }

    public enum Interrupt
    {
        None,
        Spectator,
        ObserveDead,
        GuardWarn,
        Combat,
        CommandTravel,
        CommandActivate,
        LeaveWorkstation,
    }

    public enum Speed
    {
        Walk,
        Jog,
        Run,
        FastWalk,
    }

    [Flags]
    public enum InterruptFlag
    {
        HellosToPlayer = 0x0001,
        RandomConversations = 0x0002,
        ObserveCombatBehavior = 0x0004,
        GreetCorpseBehavior = 0x0008,
        ReactionToPlayerActions = 0x0010,
        FriendlyFireComments = 0x0020,
        AggroRadiusBehavior = 0x0040,
        AllowIdleChatter = 0x0080,
        WorldInteractions = 0x0200,
        OffForImportantScene = 0x0400,
    }

    public enum DayOfWeek
    {
        Sunday = 0,
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Weekdays = 7,
        Weekends = 8,
        MondayWednesdayFriday = 9,
        TuesdayThursday = 10,
        Any = 255,
    }
    
    public enum Group
    {
        Sandbox = 0,
        HoldPosition = 1,
        SitLinkedRef = 3,
        TravelToLinkedRef = 4,
        RetreatPackage = 6,
        FollowNPC = 7,
        StayAtSelf = 8,
        Headtrack = 10,
        Patrol = 11,
        HeadtrackPlayer = 14,
        FleeArea = 15,
        FollowPlayer = 17,
        TravelBetweenLandings = 20,
        SandboxEditorLocation = 21,
        Ambush = 22,
        EscortPlayer = 23,
        SandboxInteriorUnlockDoors = 27,
        KeepEyeOn = 29,
        Sleep = 30,
        DefaultPassengerPackage = 32,
        UseWeapon = 34,
        ForceGreetWhileAimWeapon = 35,
        SandboxWalk = 36,
        ForceGreet1 = 39,
        ForceGreet2 = 40,
        SuspiciousPatrol = 41,
        AmbushAtFoundLocation = 42,
        PatrolCreature = 43,
        UseMagicAndWait = 45,
        SleepAtLair = 46,
        AnimTestPatrol = 49,
        UseMagicAndWaitNoTravel = 50,
        AnimTestSandboxPackage = 53,
        ForceGreetPatrolGuard = 55,
        PredatorSeekPrey = 57,
        FollowPlayer2 = 60,
        RangingWithPlayer = 66,
        DefaultCombatMasterTemplate = 81,
        MasterShootTarget = 134,
        ShootTarget = 145,
    }


}


partial class PackageBinaryCreateTranslation
{
    public const string BoolKey = "Bool";
    public const string FloatKey = "Float";
    public const string IntKey = "Int";
    public const string SceneKey = "Scene";
    public const string LocationKey = "Location";
    public const string SingleRefKey = "SingleRef";
    public const string TargetSelectorKey = "TargetSelector";
    public const string TopicKey = "Topic";
    public const string ObjectListKey = "ObjectList";

    public static partial void FillBinaryPackageTemplateCustom(MutagenFrame frame, IPackageInternal item, PreviousParse lastParsed)
    {
        var pkcuRecord = frame.ReadSubrecord();
        if (pkcuRecord.Content.Length != 12)
        {
            throw new ArgumentException();
        }
        var dataCount = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(pkcuRecord.Content));
        item.PackageTemplate.FormKey = FormKeyBinaryTranslation.Instance.Parse(pkcuRecord.Content.Slice(4, 4), frame.MetaData.MasterReferences);
        item.DataInputVersion = BinaryPrimitives.ReadInt32LittleEndian(pkcuRecord.Content.Slice(8));

        FillPackageData(frame.Reader, dataCount, item.Data);
    }

    public static void FillPackageData(IMutagenReadStream stream, int expectedCount, IDictionary<sbyte, APackageData> data)
    {
        // Retrieve the expected types, then skip rest of data
        var valuesPosition = stream.Position;
        var types = new List<string>(expectedCount);
        while (stream.TryReadSubrecord(out var subRecord))
        {
            switch (subRecord.RecordTypeInt)
            {
                case RecordTypeInts.ANAM:
                    types.Add(BinaryStringUtility.ProcessWholeToZString(subRecord.Content, stream.MetaData.Encodings.NonTranslated));
                    break;
                case RecordTypeInts.CNAM:
                case RecordTypeInts.BNAM:
                case RecordTypeInts.TPIC:
                case RecordTypeInts.PTDA:
                case RecordTypeInts.PDTO:
                case RecordTypeInts.PLDT:
                case RecordTypeInts.CITC:
                case RecordTypeInts.CTDA:
                case RecordTypeInts.STSC:
                    // Skip
                    break;
                default:
                    stream.Position -= subRecord.TotalLength;
                    goto done_types;
            }
        }
    done_types:

        // Parse package data
        APackageData? lastPackage = null;
        int itemIndex = 0;
        var packages = new List<APackageData>(expectedCount);
        while (stream.TryGetSubrecord(out var subRecord))
        {
            switch (subRecord.RecordTypeInt)
            {
                case RecordTypeInts.UNAM:
                    var index = (sbyte)subRecord.Content[0];
                    lastPackage = data.GetOrAdd<sbyte, APackageData>(
                        index,
                        () =>
                        {
                            return (types[itemIndex++]) switch
                            {
                                IntKey => new PackageDataInt(),
                                FloatKey => new PackageDataFloat(),
                                BoolKey => new PackageDataBool(),
                                LocationKey => new PackageDataLocation(),
                                SingleRefKey => new
                                    PackageDataTarget()
                                {
                                    Type = PackageDataTarget.Types.SingleRef
                                },
                                TargetSelectorKey => new PackageDataTarget()
                                {
                                    Type = PackageDataTarget.Types.Target
                                },
                                TopicKey => new PackageDataTopic(),
                                ObjectListKey => new PackageDataObjectList(),
                                SceneKey => new PackageDataScene(),
                                _ => throw new NotImplementedException(),
                            };
                        });
                    packages.Add(lastPackage);
                    break;
                case RecordTypeInts.PNAM:
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package flags came before index");
                    }
                    lastPackage.Flags = (APackageData.Flag)BinaryPrimitives.ReadInt32LittleEndian(subRecord.Content);
                    break;
                default:
                    goto done_indexes;
            }
            stream.Position += subRecord.TotalLength;
        }
    done_indexes:
        var actualCount = packages.Count;

        // Mark end for later
        var end = stream.Position;

        // Parse package data input values
        stream.Position = valuesPosition;
        itemIndex = -1;
        lastPackage = null;
        while (itemIndex < actualCount)
        {
            if (!stream.TryGetSubrecord(out var subRecord)) break;
            switch (subRecord.RecordTypeInt)
            {
                case RecordTypeInts.ANAM:
                    lastPackage = packages[++itemIndex];
                    stream.Position += subRecord.TotalLength;
                    break;
                case RecordTypeInts.CNAM:
                    switch (lastPackage)
                    {
                        case PackageDataBool b:
                            b.Data = subRecord.Content[0] > 0;
                            break;
                        case PackageDataFloat f:
                            f.Data = subRecord.Content.Float();
                            break;
                        case PackageDataObjectList f:
                            f.Data = subRecord.Content.Float();
                            break;
                        case PackageDataInt i:
                            i.Data = BinaryPrimitives.ReadUInt32LittleEndian(subRecord.Content);
                            break;
                        default:
                            throw new NotImplementedException();
                    }
                    stream.Position += subRecord.TotalLength;
                    break;
                case RecordTypeInts.TPIC:
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataTopic tpic)
                    {
                        tpic.TPIC = subRecord.Content.ToArray();
                    }
                    else
                    {
                        throw new ArgumentException("Encountered TPIC for a non-target data package");
                    }
                    stream.Position += subRecord.TotalLength;
                    break;
                case RecordTypeInts.PTDA:
                {
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataTarget target)
                    {
                        stream.Position += subRecord.HeaderLength;
                        target.Target = APackageTarget.CreateFromBinary(new MutagenFrame(stream));
                    }
                    else
                    {
                        throw new ArgumentException("Encountered target for a non-target data package");
                    }
                }
                    break;
                case RecordTypeInts.STSC:
                {
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataScene scene)
                    {
                        stream.Position += subRecord.HeaderLength;
                        scene.Scene.SetTo(FormKeyBinaryTranslation.Instance.Parse(stream));
                    }
                    else
                    {
                        throw new ArgumentException("Encountered target for a non-target data package");
                    }
                }
                    break;
                case RecordTypeInts.CITC:
                case RecordTypeInts.CTDA:
                {
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataTarget target)
                    {
                        target.Conditions.SetTo(
                            Mutagen.Bethesda.Plugins.Binary.Translations.ListBinaryTranslation<Condition>.Instance.ParsePerItem(
                                    reader: new MutagenFrame(stream),
                                    countLengthLength: 4,
                                    countRecord: RecordTypes.CITC,
                                    triggeringRecord: Condition_Registration.TriggerSpecs,
                                    transl: Condition.TryCreateFromBinary));
                    }
                    else
                    {
                        throw new ArgumentException("Encountered target for a non-target data package");
                    }
                }
                    break;
                case RecordTypeInts.PDTO:
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataTopic topic)
                    {
                        topic.Topics.SetTo(ATopicReferenceBinaryCreateTranslation.Factory(new MutagenFrame(stream)));
                    }
                    else
                    {
                        throw new ArgumentException("Encountered target for a non-target data package");
                    }
                    break;
                case RecordTypeInts.PLDT:
                    if (lastPackage == null)
                    {
                        throw new ArgumentException("Package data came before index");
                    }
                    if (lastPackage is PackageDataLocation loc)
                    {
                        stream.Position += subRecord.HeaderLength;
                        loc.Location = Mutagen.Bethesda.Starfield.LocationTargetRadius.CreateFromBinary(new MutagenFrame(stream).SpawnWithLength(subRecord.ContentLength));
                    }
                    else
                    {
                        throw new ArgumentException("Encountered location for a non-location data package");
                    }
                    break;
                default:
                    goto done;
            }
        }

    done:
        // Go back to end to continue
        stream.Position = end;
    }

    public static partial void FillBinaryPackageGroupCustom(MutagenFrame frame, IPackageInternal item, PreviousParse lastParsed)
    {
        item.PackageGroup = (Package.Group)frame.ReadSubrecord(RecordTypes.XNAM).Content[0];
        // A package without a procedure tree has its data input names directly after XNAM
        AbsorbPackageData(frame.Reader, item.Data);
    }

    public static partial void FillBinaryProcedureTreeCustom(MutagenFrame frame, IPackageInternal item, PreviousParse lastParsed)
    {
        item.ProcedureTree.SetTo(
            ListBinaryTranslation<PackageBranch>.Instance.Parse(
                reader: frame.SpawnAll(),
                triggeringRecord: RecordTypes.ANAM,
                transl: (MutagenFrame r, [MaybeNullWhen(false)] out PackageBranch listSubItem, TypedParseParams translationParams) =>
                {
                    listSubItem = PackageBranch.CreateFromBinary(r);
                    return true;
                }));
        AbsorbPackageData(frame.Reader, item.Data);
    }

    public static void AbsorbPackageData(IMutagenReadStream stream, IDictionary<sbyte, APackageData> dict)
    {
        APackageData? lastPackage = null;
        while (stream.TryGetSubrecord(out var subRecord))
        {
            switch (subRecord.RecordTypeInt)
            {
                case RecordTypeInts.UNAM:
                    lastPackage = dict.GetOrAdd((sbyte)subRecord.Content[0], () => new APackageData());
                    break;
                case RecordTypeInts.BNAM:
                    lastPackage!.Name = BinaryStringUtility.ProcessWholeToZString(subRecord.Content, stream.MetaData.Encodings.NonTranslated);
                    break;
                case RecordTypeInts.PNAM:
                    lastPackage!.Flags = (APackageData.Flag)BinaryPrimitives.ReadInt32LittleEndian(subRecord.Content);
                    break;
                default:
                    return;
            }
            stream.Position += subRecord.TotalLength;
        }
    }
}

partial class PackageBinaryWriteTranslation
{
    public static partial void WriteBinaryPackageTemplateCustom(MutagenWriter writer, IPackageGetter item)
    {
        var data = item.Data;
        long jumpbackPos;
        using (HeaderExport.Subrecord(writer, RecordTypes.PKCU))
        {
            jumpbackPos = writer.Position;
            writer.Write(data.Count);
            FormKeyBinaryTranslation.Instance.Write(writer, item.PackageTemplate);
            writer.Write(item.DataInputVersion);
        }

        HashSet<sbyte> addedKeys = new HashSet<sbyte>();
        foreach (var kv in data.OrderBy(k => k.Key))
        {
            var val = kv.Value;
            var typeStr = val switch
            {
                PackageDataBool => PackageBinaryCreateTranslation.BoolKey,
                PackageDataInt => PackageBinaryCreateTranslation.IntKey,
                PackageDataTarget { Type: PackageDataTarget.Types.Target } => PackageBinaryCreateTranslation.TargetSelectorKey,
                PackageDataTarget { Type: PackageDataTarget.Types.SingleRef } => PackageBinaryCreateTranslation.SingleRefKey,
                PackageDataFloat => PackageBinaryCreateTranslation.FloatKey,
                PackageDataObjectList => PackageBinaryCreateTranslation.ObjectListKey,
                PackageDataTopic => PackageBinaryCreateTranslation.TopicKey,
                PackageDataLocation => PackageBinaryCreateTranslation.LocationKey,
                PackageDataScene => PackageBinaryCreateTranslation.SceneKey,
                _ => null,
            };
            if (typeStr == null) continue;
            addedKeys.Add(kv.Key);
            using (HeaderExport.Subrecord(writer, RecordTypes.ANAM))
            {
                writer.Write(typeStr, StringBinaryType.NullTerminate, writer.MetaData.Encodings.NonTranslated);
            }
            switch (val)
            {
                case PackageDataBool b:
                    using (HeaderExport.Subrecord(writer, RecordTypes.CNAM))
                    {
                        writer.Write((byte)(b.Data ? 1 : 0));
                    }
                    break;
                case PackageDataInt i:
                    using (HeaderExport.Subrecord(writer, RecordTypes.CNAM))
                    {
                        writer.Write(i.Data);
                    }
                    break;
                case PackageDataFloat f:
                    using (HeaderExport.Subrecord(writer, RecordTypes.CNAM))
                    {
                        writer.Write(f.Data);
                    }
                    break;
                case PackageDataObjectList list:
                    if (list.Data != null)
                    {
                        using (HeaderExport.Subrecord(writer, RecordTypes.CNAM))
                        {
                            writer.Write(list.Data);
                        }
                    }
                    break;
                case PackageDataTopic topic:
                    ATopicReferenceBinaryWriteTranslation.Write(writer, topic.Topics);
                    if (topic.TPIC is { } tpic)
                    {
                        using (HeaderExport.Subrecord(writer, RecordTypes.TPIC))
                        {
                            writer.Write(tpic);
                        }
                    }
                    break;
                case PackageDataTarget target:
                    using (HeaderExport.Subrecord(writer, RecordTypes.PTDA))
                    {
                        APackageTargetBinaryWriteTranslation.WriteCustom(writer, target.Target);
                    }
                    Mutagen.Bethesda.Plugins.Binary.Translations.ListBinaryTranslation<IConditionGetter>.Instance.WriteWithCounter(
                        writer: writer,
                        items: target.Conditions,
                        counterType: RecordTypes.CITC,
                        counterLength: 4,
                        transl: (MutagenWriter subWriter, IConditionGetter subItem, TypedWriteParams conv) =>
                        {
                            var Item = subItem;
                            ((ConditionBinaryWriteTranslation)((IBinaryItem)Item).BinaryWriteTranslator).Write(
                                item: Item,
                                writer: subWriter,
                                translationParams: conv);
                        });
                    break;
                case PackageDataLocation loc:
                    using (HeaderExport.Subrecord(writer, RecordTypes.PLDT))
                    {
                        loc.Location.WriteToBinary(writer);
                    }
                    break;
                case PackageDataScene scene:
                    FormLinkBinaryTranslation.Instance.WriteNullable(writer, scene.Scene, RecordTypes.STSC);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        var jumpForwardPos = writer.Position;
        writer.Position = jumpbackPos;
        writer.Write(addedKeys.Count);
        writer.Position = jumpForwardPos;

        foreach (var k in addedKeys.OrderBy(k => k))
        {
            using (HeaderExport.Subrecord(writer, RecordTypes.UNAM))
            {
                writer.Write(k);
            }
        }
    }

    public static partial void WriteBinaryPackageGroupCustom(MutagenWriter writer, IPackageGetter item)
    {
        using (HeaderExport.Subrecord(writer, RecordTypes.XNAM))
        {
            writer.Write((byte)item.PackageGroup);
        }
    }

    public static partial void WriteBinaryProcedureTreeCustom(MutagenWriter writer, IPackageGetter item)
    {
        foreach (var branch in item.ProcedureTree)
        {
            branch.WriteToBinary(writer);
        }
    
        var data = item.Data;
        foreach (var val in data.OrderBy(k => k.Key))
        {
            var name = val.Value.Name;
            var flags = val.Value.Flags;
            if (name == null && flags == null) continue;
            using (HeaderExport.Subrecord(writer, RecordTypes.UNAM))
            {
                writer.Write(val.Key);
            }
            if (name != null)
            {
                using (HeaderExport.Subrecord(writer, RecordTypes.BNAM))
                {
                    writer.Write(name, StringBinaryType.NullTerminate, writer.MetaData.Encodings.NonTranslated);
                }
            }
            if (flags != null)
            {
                using (HeaderExport.Subrecord(writer, RecordTypes.PNAM))
                {
                    writer.Write((int)flags);
                }
            }
        }
    }
}

partial class PackageBinaryOverlay
{
    public IReadOnlyList<IPackageBranchGetter> ProcedureTree { get; private set; } = [];

    private readonly Dictionary<sbyte, APackageData> _packageData = new Dictionary<sbyte, APackageData>();
    public IReadOnlyDictionary<sbyte, IAPackageDataGetter> Data => _packageData.Covariant<sbyte, APackageData, IAPackageDataGetter>();

    public int DataInputVersion { get; private set; }

    FormLink<IPackageGetter> _packageTemplate = null!;
    public partial IFormLinkGetter<IPackageGetter> GetPackageTemplateCustom() => _packageTemplate;

    partial void PackageTemplateCustomParse(
        OverlayStream stream,
        int finalPos,
        int offset)
    {
        var pkcu = stream.ReadSubrecord();
        var count = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(pkcu.Content));
        _packageTemplate = FormKeyBinaryTranslation.Instance.Parse(pkcu.Content.Slice(4), _package.MetaData.MasterReferences);
        DataInputVersion = BinaryPrimitives.ReadInt32LittleEndian(pkcu.Content.Slice(8));

        PackageBinaryCreateTranslation.FillPackageData(
            new MutagenInterfaceReadStream(stream, _package.MetaData), count, _packageData);
    }

    private int? _packageGroupLocation;
    public partial Package.Group GetPackageGroupCustom() => _packageGroupLocation is { } location
        ? (Package.Group)HeaderTranslation.ExtractSubrecordMemory(_recordData, location, _package.MetaData)[0]
        : default;

    partial void PackageGroupCustomParse(
        OverlayStream stream,
        int finalPos,
        int offset)
    {
        _packageGroupLocation = stream.Position - offset;
        stream.ReadSubrecord();
        PackageBinaryCreateTranslation.AbsorbPackageData(
            new MutagenInterfaceReadStream(stream, _package.MetaData), _packageData);
    }

    partial void ProcedureTreeCustomParse(
        OverlayStream stream,
        int finalPos,
        int offset,
        RecordType type,
        PreviousParse lastParsed)
    {
        this.ProcedureTree = this.ParseRepeatedTypelessSubrecord<IPackageBranchGetter>(
            stream: stream,
            translationParams: null,
            trigger: RecordTypes.ANAM,
            factory: PackageBranchBinaryOverlay.PackageBranchFactory);
        PackageBinaryCreateTranslation.AbsorbPackageData(
            new MutagenInterfaceReadStream(stream, _package.MetaData), _packageData);
    }
}