using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Strings;
using Noggog;
using Mutagen.Bethesda.Plugins.Records.Internals;
using Mutagen.Bethesda.Strings.DI;

namespace Mutagen.Bethesda.Plugins.Meta;

/// <summary> 
/// Reference for all the alignment and length constants related to a specific game 
/// </summary> 
public sealed record GameConstants
{
    /// <summary> 
    /// Associated game type 
    /// </summary> 
    public GameRelease Release { get; init; }

    /// <summary> 
    /// Length of the Mod header's metadata, excluding content 
    /// </summary> 
    public sbyte ModHeaderLength { get; }

    /// <summary> 
    /// Length of the Mod header's non-fundamental metadata 
    /// </summary> 
    public sbyte ModHeaderFluffLength { get; }

    /// <summary> 
    /// Group constants 
    /// </summary> 
    public GroupConstants GroupConstants { get; }

    /// <summary> 
    /// Major Record constants 
    /// </summary> 
    public MajorRecordConstants MajorConstants { get; }

    /// <summary> 
    /// Sub Record constants 
    /// </summary> 
    public RecordHeaderConstants SubConstants { get; }

    public ReadOnlyMemorySlice<Language> Languages { get; }
    public EncodingBundle Encodings { get; }

    public IReadOnlyCollection<RecordType> HeaderOverflow { get; } = new SingleCollection<RecordType>(RecordTypes.XXXX);

    public bool HasEnabledMarkers { get; init; }
    
    public ushort? DefaultFormVersion { get; init; }
    
    public float? DefaultModHeaderVersion { get; init; }
    
    public string? MyDocumentsString { get; init; }
    
    public bool PluginsFileInGameFolder { get; init; }
    
    public string IniName { get; init; }
    
    public uint DefaultHighRangeFormID { get; init; }
    
    public float? UseLowerRangeFormIDVersion { get; init; }
    
    public StringsLanguageFormat? StringsLanguageFormat { get; init; }

    public string DataFolderRelativePath { get; init; } = "Data";

    public bool UsesStrings => StringsLanguageFormat != null;
    
    public bool SeparateMasterLoadOrders { get; init; }
    public int? SmallMasterFlag { get; }
    public int? MediumMasterFlag { get; }

    /// <summary>
    /// Whether a .esm or .esl extension makes a plugin a master, as the master flag does
    /// </summary>
    public bool ExtensionMarksMaster { get; init; }

    /// <summary>
    /// Whether a plugin that is not a master lists its overridden forms
    /// </summary>
    public bool AlwaysListsOverriddenForms { get; init; }

    /// <summary>
    /// Types of top-level record whose overrides are listed as overridden forms
    /// </summary>
    public IReadOnlyCollection<RecordType> TopLevelOverriddenFormTypes { get; init; } = [];

    /// <summary>
    /// Types of record whose child records' overrides are not listed as overridden forms
    /// </summary>
    public IReadOnlyCollection<RecordType> OverriddenFormsExcludedParentTypes { get; init; } = [];

    public GameConstants(
        GameRelease release,
        sbyte modHeaderLength,
        sbyte modHeaderFluffLength,
        GroupConstants groupConstants,
        MajorRecordConstants majorConstants,
        RecordHeaderConstants subConstants,
        Language[] languages,
        StringsLanguageFormat? languageFormat,
        EncodingBundle encodings,
        bool hasEnabledMarkers,
        ushort? defaultFormVersion,
        float? defaultModHeaderVersion,
        string? myDocumentsString,
        bool pluginsFileInGameFolder,
        string iniName,
        uint defaultHighRangeFormId, 
        float? useLowerRangeFormIdVersion,
        bool separateMasterLoadOrders,
        int? smallMasterFlag,
        int? mediumMasterFlag)
    {
        Release = release;
        ModHeaderLength = modHeaderLength;
        ModHeaderFluffLength = modHeaderFluffLength;
        GroupConstants = groupConstants;
        MajorConstants = majorConstants;
        SubConstants = subConstants;
        Languages = languages;
        Encodings = encodings;
        HasEnabledMarkers = hasEnabledMarkers;
        DefaultFormVersion = defaultFormVersion;
        DefaultModHeaderVersion = defaultModHeaderVersion;
        MyDocumentsString = myDocumentsString;
        PluginsFileInGameFolder = pluginsFileInGameFolder;
        StringsLanguageFormat = languageFormat;
        IniName = iniName;
        DefaultHighRangeFormID = defaultHighRangeFormId;
        UseLowerRangeFormIDVersion = useLowerRangeFormIdVersion;
        SeparateMasterLoadOrders = separateMasterLoadOrders;
        SmallMasterFlag = smallMasterFlag;
        MediumMasterFlag = mediumMasterFlag;
    }

    /// <summary> 
    /// Readonly singleton of Oblivion game constants 
    /// </summary> 
    public static readonly GameConstants Oblivion = new GameConstants(
        release: GameRelease.Oblivion,
        modHeaderLength: 20,
        modHeaderFluffLength: 12,
        groupConstants: new GroupConstants(
            ObjectType.Group,
            headerLength: 20,
            lengthLength: 4,
            cell: new GroupCellConstants(6, SubTypes: new[] { 8, 9, 10 }),
            world: new GroupWorldConstants(
                TopGroupType: 1,
                CellGroupTypes: new[] { 2, 4 },
                CellSubGroupTypes: new[] { 3, 5 }),
            topic: new GroupTopicConstants(7),
            hasSubGroups: new int[] { 1, 2, 4, 6, 7 },
            hasParentFormId: new int[] { 1, 6, 7, 8, 9, 10 },
            new GroupNesting[]
            {
                new GroupNesting(2,
                    new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 3,
                        new GroupNesting(RecordTypes.CELL, 6,
                            new GroupNesting(8),
                            new GroupNesting(9),
                            new GroupNesting(10)))),
                new GroupNesting(RecordTypes.DIAL, 7),
                new GroupNesting(RecordTypes.WRLD, HasTopLevelRecordType: true, 1,
                    new GroupNesting(RecordTypes.CELL, 6,
                        new GroupNesting(8),
                        new GroupNesting(9),
                        new GroupNesting(10)),
                    new GroupNesting(4,
                        new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 5,
                            new GroupNesting(RecordTypes.CELL, 6,
                                new GroupNesting(8),
                                new GroupNesting(9),
                                new GroupNesting(10))))),
            }),
        majorConstants: new MajorRecordConstants(
            headerLength: 20,
            lengthLength: 4,
            flagsLoc: 8,
            formIDloc: 12,
            formVersionLoc: null),
        subConstants: new RecordHeaderConstants(
            ObjectType.Subrecord,
            headerLength: 6,
            lengthLength: 2),
        languages: [],
        languageFormat: null,
        hasEnabledMarkers: false,
        defaultFormVersion: null,
        defaultModHeaderVersion: 1f,
        defaultHighRangeFormId: 0x800,
        useLowerRangeFormIdVersion: null,
        myDocumentsString: "Oblivion",
        iniName: "Oblivion",
        separateMasterLoadOrders: false,
        pluginsFileInGameFolder: false,
        smallMasterFlag: null,
        mediumMasterFlag: null,
        encodings: new(NonTranslated: MutagenEncoding._1252, NonLocalized: MutagenEncoding._1252));

    public static readonly GameConstants OblivionRE = Oblivion with
    {
        PluginsFileInGameFolder = true,
        DataFolderRelativePath = Path.Combine("OblivionRemastered", "Content", "Dev", "ObvData", "Data")
    };

    public static readonly GameConstants Fallout3 = new GameConstants(
        release: GameRelease.Fallout3,
        modHeaderLength: 24,
        modHeaderFluffLength: 16,
        groupConstants: new GroupConstants(
            ObjectType.Group,
            headerLength: 24,
            lengthLength: 4,
            cell: new GroupCellConstants(6, SubTypes: new[] { 8, 9, 10 }),
            world: new GroupWorldConstants(
                TopGroupType: 1,
                CellGroupTypes: new[] { 2, 4 },
                CellSubGroupTypes: new[] { 3, 5 }),
            topic: new GroupTopicConstants(7),
            hasSubGroups: new int[] { 1, 2, 4, 6, 7 },
            hasParentFormId: new int[] { 1, 6, 7, 8, 9, 10 },
            new GroupNesting[]
            {
                new GroupNesting(2,
                    new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 3,
                        new GroupNesting(RecordTypes.CELL, 6,
                            new GroupNesting(8),
                            new GroupNesting(9),
                            new GroupNesting(10)))),
                new GroupNesting(RecordTypes.DIAL, 7),
                new GroupNesting(RecordTypes.WRLD, HasTopLevelRecordType: true, 1,
                    new GroupNesting(RecordTypes.CELL, 6,
                        new GroupNesting(8),
                        new GroupNesting(9),
                        new GroupNesting(10)),
                    new GroupNesting(4,
                        new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 5,
                            new GroupNesting(RecordTypes.CELL, 6,
                                new GroupNesting(8),
                                new GroupNesting(9),
                                new GroupNesting(10))))),
            }),
        majorConstants: new MajorRecordConstants(
            headerLength: 24,
            lengthLength: 4,
            flagsLoc: 8,
            formIDloc: 12,
            formVersionLoc: 20),
        subConstants: new RecordHeaderConstants(
            ObjectType.Subrecord,
            headerLength: 6,
            lengthLength: 2),
        languages: [],
        languageFormat: null,
        hasEnabledMarkers: false,
        defaultFormVersion: 40,
        defaultModHeaderVersion: 0.94f,
        defaultHighRangeFormId: 0x800,
        useLowerRangeFormIdVersion: null,
        myDocumentsString: "Fallout3",
        iniName: "Fallout3",
        separateMasterLoadOrders: false,
        pluginsFileInGameFolder: false,
        smallMasterFlag: null,
        mediumMasterFlag: null,
        encodings: new(NonTranslated: MutagenEncoding._1252, NonLocalized: MutagenEncoding._1252))
    {
        OverriddenFormsExcludedParentTypes = [RecordTypes.WRLD],
    };

    public static readonly GameConstants FalloutNV = Fallout3 with
    {
        Release = GameRelease.FalloutNV,
        DefaultModHeaderVersion = 1.34f,
        MyDocumentsString = "FalloutNV",
        IniName = "FalloutNV",
    };

    /// <summary>
    /// Readonly singleton of Skyrim LE game constants
    /// </summary>
    public static readonly GameConstants SkyrimLE = new GameConstants(
        release: GameRelease.SkyrimLE,
        modHeaderLength: 24,
        modHeaderFluffLength: 16,
        groupConstants: new GroupConstants(
            ObjectType.Group,
            headerLength: 24,
            lengthLength: 4,
            cell: new GroupCellConstants(6, SubTypes: new[] { 8, 9 }),
            world: new GroupWorldConstants(
                TopGroupType: 1,
                CellGroupTypes: new[] { 2, 4 },
                CellSubGroupTypes: new[] { 3, 5 }),
            topic: new GroupTopicConstants(7),
            hasSubGroups: new int[] { 1, 2, 4, 6, 7 },
            hasParentFormId: new int[] {  }, // ToDo
            new GroupNesting[]
            {
                new GroupNesting(2,
                    new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 3,
                        new GroupNesting(RecordTypes.CELL, 6,
                            new GroupNesting(8),
                            new GroupNesting(9)))),
                new GroupNesting(RecordTypes.DIAL, 7),
                new GroupNesting(RecordTypes.WRLD, HasTopLevelRecordType: true, 1,
                    new GroupNesting(RecordTypes.CELL, 6,
                        new GroupNesting(8),
                        new GroupNesting(9)),
                    new GroupNesting(4,
                        new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 5,
                            new GroupNesting(RecordTypes.CELL, 6,
                                new GroupNesting(8),
                                new GroupNesting(9))))),
            }),
        majorConstants: new MajorRecordConstants(
            headerLength: 24,
            lengthLength: 4,
            flagsLoc: 8,
            formIDloc: 12,
            formVersionLoc: 20),
        subConstants: new RecordHeaderConstants(
            ObjectType.Subrecord,
            headerLength: 6,
            lengthLength: 2),
        languages: new Language[]
        {
            Language.English,
            Language.French,
            Language.Italian,
            Language.German,
            Language.Spanish,
            Language.Polish,
            Language.Chinese,
            Language.Japanese,
            Language.Russian,
        },
        languageFormat: Strings.StringsLanguageFormat.FullName,
        hasEnabledMarkers: false,
        defaultFormVersion: 43,
        defaultModHeaderVersion: 1.70f,
        defaultHighRangeFormId: 0x800,
        useLowerRangeFormIdVersion: 1.71f,
        myDocumentsString: "Skyrim",
        iniName: "Skyrim",
        separateMasterLoadOrders: false,
        pluginsFileInGameFolder: false,
        smallMasterFlag: 0x0000_0200,
        mediumMasterFlag: null,
        encodings: new(NonTranslated: MutagenEncoding._1252, NonLocalized: MutagenEncoding._1252))
    {
        TopLevelOverriddenFormTypes = [RecordTypes.DIAL, RecordTypes.SCEN, RecordTypes.DLBR],
        OverriddenFormsExcludedParentTypes = [RecordTypes.WRLD],
    };

    public static readonly GameConstants EnderalLE = SkyrimLE with
    {
        Release = GameRelease.EnderalLE,
        MyDocumentsString = "Enderal",
        IniName = "Enderal",
    };
    
    /// <summary>
    /// Readonly singleton of Skyrim SE game constants
    /// </summary>
    public static readonly GameConstants SkyrimSE = SkyrimLE with
    {
        Release = GameRelease.SkyrimSE,
        HasEnabledMarkers = true,
        DefaultFormVersion = 44,
        DefaultModHeaderVersion = 1.71f,
        MyDocumentsString = "Skyrim Special Edition",
        ExtensionMarksMaster = true,
    };
    
    /// <summary> 
    /// Readonly singleton of Skyrim SE game constants 
    /// </summary> 
    public static readonly GameConstants SkyrimSEGog = SkyrimSE with
    {
        Release = GameRelease.SkyrimSEGog,
        MyDocumentsString = "Skyrim Special Edition GOG",
    };

    /// <summary> 
    /// Readonly singleton of Skyrim SE game constants 
    /// </summary> 
    public static readonly GameConstants SkyrimVR = SkyrimSE with
    {
        Release = GameRelease.SkyrimVR,
        MyDocumentsString = "Skyrim VR",
        IniName = "SkyrimVR",
    };

    public static readonly GameConstants EnderalSE = SkyrimSE with
    {
        Release = GameRelease.EnderalSE,
        MyDocumentsString = "Enderal Special Edition",
        IniName = "Enderal",
    };

    public static readonly GameConstants EnderalSEGog = SkyrimSE with
    {
        Release = GameRelease.EnderalSEGog,
        MyDocumentsString = "Enderal Special Edition GOG",
        IniName = "Enderal",
    };

    /// <summary> 
    /// Readonly singleton of Fallout4 game constants 
    /// </summary> 
    public static readonly GameConstants Fallout4 = new GameConstants(
        release: GameRelease.Fallout4,
        modHeaderLength: 24,
        modHeaderFluffLength: 16,
        groupConstants: new GroupConstants(
            ObjectType.Group,
            headerLength: 24,
            lengthLength: 4,
            cell: new GroupCellConstants(6, SubTypes: new[] { 8, 9 }),
            world: new GroupWorldConstants(
                TopGroupType: 1,
                CellGroupTypes: new[] { 2, 4 },
                CellSubGroupTypes: new[] { 3, 5 }),
            topic: new GroupTopicConstants(7),
            hasSubGroups: new int[] { 1, 2, 4, 6, 7, 10 },
            hasParentFormId: new int[] {  }, // ToDo
            new GroupNesting[]
            {
                new GroupNesting(2,
                    new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 3,
                        new GroupNesting(RecordTypes.CELL, 6,
                            new GroupNesting(8),
                            new GroupNesting(9)))),
                new GroupNesting(RecordTypes.QUST, HasTopLevelRecordType: true, 10,
                    new GroupNesting(RecordTypes.DIAL, 7)),
                new GroupNesting(RecordTypes.WRLD, HasTopLevelRecordType: true, 1,
                    new GroupNesting(RecordTypes.CELL, 6,
                        new GroupNesting(8),
                        new GroupNesting(9)),
                    new GroupNesting(4,
                        new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 5,
                            new GroupNesting(RecordTypes.CELL, 6,
                                new GroupNesting(8),
                                new GroupNesting(9))))),
            })
        {
            Quest = new GroupQuestConstants(10)
        },
        majorConstants: new MajorRecordConstants(
            headerLength: 24,
            lengthLength: 4,
            flagsLoc: 8,
            formIDloc: 12,
            formVersionLoc: 20),
        subConstants: new RecordHeaderConstants(
            ObjectType.Subrecord,
            headerLength: 6,
            lengthLength: 2),
        languages: new Language[]
        {
            Language.English,
            Language.German,
            Language.Italian,
            Language.Spanish,
            Language.Spanish_Mexico,
            Language.French,
            Language.Polish,
            Language.Portuguese_Brazil,
            Language.Chinese,
            Language.Russian,
            Language.Japanese,
        },
        languageFormat: Strings.StringsLanguageFormat.Iso,
        hasEnabledMarkers: true,
        defaultFormVersion: 131,
        defaultModHeaderVersion: 1f,
        defaultHighRangeFormId: 0x800,
        useLowerRangeFormIdVersion: 1f,
        myDocumentsString: "Fallout4",
        iniName: "Fallout4",
        separateMasterLoadOrders: false,
        pluginsFileInGameFolder: false,
        smallMasterFlag: 0x0000_0200,
        mediumMasterFlag: null,
        encodings: new(NonTranslated: MutagenEncoding._1252, NonLocalized: MutagenEncoding._1252))
    {
        ExtensionMarksMaster = true,
        AlwaysListsOverriddenForms = true,
        OverriddenFormsExcludedParentTypes = [RecordTypes.WRLD],
    };

    public static readonly GameConstants Fallout4VR = Fallout4 with
    {
        Release = GameRelease.Fallout4VR,
        MyDocumentsString = null,
        IniName = "Fallout4",
    };

    /// <summary>
    /// Readonly singleton of Starfield game constants
    /// </summary>
    public static readonly GameConstants Starfield = new GameConstants(
        release: GameRelease.Starfield,
        modHeaderLength: 24,
        modHeaderFluffLength: 16,
        groupConstants: new GroupConstants(
            ObjectType.Group,
            headerLength: 24,
            lengthLength: 4,
            cell: new GroupCellConstants(6, SubTypes: new[] { 8, 9 }),
            world: new GroupWorldConstants(
                TopGroupType: 1,
                CellGroupTypes: new[] { 2, 4 },
                CellSubGroupTypes: new[] { 3, 5 }),
            topic: new GroupTopicConstants(7),
            hasSubGroups: new int[] { 1, 2, 4, 6, 7, 10 },
            hasParentFormId: new int[] {  }, // ToDo
            new GroupNesting[]
            {
                new GroupNesting(2,
                    new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 3,
                        new GroupNesting(RecordTypes.CELL, 6,
                            new GroupNesting(8),
                            new GroupNesting(9)))),
                new GroupNesting(RecordTypes.QUST, HasTopLevelRecordType: true, 10,
                    new GroupNesting(RecordTypes.DIAL, 7)),
                new GroupNesting(RecordTypes.WRLD, HasTopLevelRecordType: true, 1,
                    new GroupNesting(RecordTypes.CELL, 6,
                        new GroupNesting(8),
                        new GroupNesting(9)),
                    new GroupNesting(4,
                        new GroupNesting(RecordTypes.CELL, HasTopLevelRecordType: true, 5,
                            new GroupNesting(RecordTypes.CELL, 6,
                                new GroupNesting(8),
                                new GroupNesting(9))))),
            })
        {
            Quest = new GroupQuestConstants(10)
        },
        majorConstants: new MajorRecordConstants(
            headerLength: 24,
            lengthLength: 4,
            flagsLoc: 8,
            formIDloc: 12,
            formVersionLoc: 20),
        subConstants: new RecordHeaderConstants(
            ObjectType.Subrecord,
            headerLength: 6,
            lengthLength: 2),
        languages: new Language[]
        {
            Language.English,
            Language.German,
            Language.Italian,
            Language.Spanish,
            Language.Spanish_Mexico,
            Language.French,
            Language.Polish,
            Language.Portuguese_Brazil,
            Language.Chinese,
            Language.Russian,
            Language.Japanese,
        },
        languageFormat: Strings.StringsLanguageFormat.Iso,
        hasEnabledMarkers: true,
        defaultFormVersion: 576,
        defaultModHeaderVersion: 0.96f,
        defaultHighRangeFormId: 0x800,
        useLowerRangeFormIdVersion: 0f,
        myDocumentsString: null,
        iniName: "Starfield",
        separateMasterLoadOrders: true,
        pluginsFileInGameFolder: false,
        smallMasterFlag: 0x0000_0100,
        mediumMasterFlag: 0x0000_0400,
        encodings: new(NonTranslated: MutagenEncoding._1252, NonLocalized: MutagenEncoding._1252))
    {
        ExtensionMarksMaster = true,
        AlwaysListsOverriddenForms = true,
        OverriddenFormsExcludedParentTypes = [RecordTypes.WRLD],
    };

    /// <summary> 
    /// Returns record constants related to a certain ObjectType 
    /// </summary> 
    /// <param name="type">ObjectType to query</param> 
    /// <returns>Record Constants associated with type</returns> 
    public RecordHeaderConstants Constants(ObjectType type)
    {
        return type switch
        {
            ObjectType.Subrecord => SubConstants,
            ObjectType.Record => MajorConstants,
            ObjectType.Group => GroupConstants,
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary> 
    /// Returns GameConstant readonly singleton associated with a game release  
    /// </summary> 
    /// <param name="release">Game Release to query</param> 
    /// <returns>GameConstant readonly singleton associated with mode</returns> 
    public static GameConstants Get(GameRelease release)
    {
        return release switch
        {
            GameRelease.Oblivion => Oblivion,
            GameRelease.OblivionRE => OblivionRE,
            GameRelease.SkyrimLE => SkyrimLE,
            GameRelease.EnderalLE => EnderalLE,
            GameRelease.SkyrimSE => SkyrimSE,
            GameRelease.SkyrimSEGog => SkyrimSEGog,
            GameRelease.EnderalSE => EnderalSE,
            GameRelease.EnderalSEGog => EnderalSEGog,
            GameRelease.SkyrimVR => SkyrimVR,
            GameRelease.Fallout3 => Fallout3,
            GameRelease.FalloutNV => FalloutNV,
            GameRelease.Fallout4 => Fallout4,
            GameRelease.Fallout4VR => Fallout4VR,
            GameRelease.Starfield => Starfield,
            _ => throw new NotImplementedException()
        };
    }

    public static implicit operator GameConstants(GameRelease mode)
    {
        return Get(mode);
    }
}
