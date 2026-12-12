using System.Diagnostics.CodeAnalysis;
using System.IO.Abstractions;
using Mutagen.Bethesda.Plugins.Binary.Headers;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Exceptions;
using Mutagen.Bethesda.Plugins.Masters;
using Mutagen.Bethesda.Plugins.Meta;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Noggog;

namespace Mutagen.Bethesda.Plugins.Cache.Internals;

/// <summary>
/// Masters of a mod being read, which are only opened once a lookup actually needs them. <br />
/// A mod only needs its masters' records when it asks for the type of a record from another mod,
/// which most mods never do, so this keeps a master that can't be opened from failing reads that never touch it.
/// </summary>
internal sealed class LazyMasterLinkCaches
{
    private readonly GameRelease _release;
    private readonly DirectoryPath _dataFolder;
    private readonly IFileSystem _fileSystem;
    private readonly IReadOnlyList<IModMasterStyledGetter> _masterFlags;
    private readonly HashSet<ModKey> _masterFlagKeys;
    private readonly bool _separateMasterLoadOrders;

    // Same masters twice: in load order for the winning override search, and by key for the origin lookup
    private readonly (ModKey ModKey, Lazy<ILinkCache> Cache)[] _masters;
    private readonly Dictionary<ModKey, Lazy<ILinkCache>> _mastersByKey;

    public LazyMasterLinkCaches(
        GameRelease release,
        DirectoryPath dataFolder,
        IFileSystem fileSystem,
        IReadOnlyList<ModPath> masters,
        IReadOnlyList<IModMasterStyledGetter> masterFlags)
    {
        _release = release;
        _dataFolder = dataFolder;
        _fileSystem = fileSystem;
        _masterFlags = masterFlags;
        _masterFlagKeys = masterFlags.Select(x => x.ModKey).ToHashSet();
        _separateMasterLoadOrders = GameConstants.Get(release).SeparateMasterLoadOrders;
        _masters = masters
            .Select(m => (m.ModKey, new Lazy<ILinkCache>(() => Open(m))))
            .ToArray();
        _mastersByKey = _masters.ToDictionary(x => x.ModKey, x => x.Cache);
    }

    /// <summary>
    /// Resolves a record from the masters, looking in the mod that the FormKey originates from first.
    /// If it's not there (an injected record, or the origin isn't a master on disk), falls back to the
    /// winning override: the remaining masters are checked from the end of the load order backward.
    /// Masters are opened only as they're reached.
    /// </summary>
    public bool TryResolve(FormKey formKey, [MaybeNullWhen(false)] out IMajorRecordGetter record)
    {
        if (_mastersByKey.TryGetValue(formKey.ModKey, out var origin)
            && origin.Value.TryResolve(formKey, typeof(IMajorRecordGetter), out record))
        {
            return true;
        }

        for (int i = _masters.Length - 1; i >= 0; i--)
        {
            var master = _masters[i];
            if (master.ModKey == formKey.ModKey) continue;
            if (master.Cache.Value.TryResolve(formKey, typeof(IMajorRecordGetter), out record))
            {
                return true;
            }
        }

        record = null;
        return false;
    }

    /// <summary>
    /// Resolves a record from the masters, as <see cref="TryResolve(FormKey, out IMajorRecordGetter)"/>,
    /// and checks it is of the given type.  A record of another type is a miss, without searching further.
    /// </summary>
    public bool TryResolve(FormKey formKey, Type type, [MaybeNullWhen(false)] out IMajorRecordGetter record)
    {
        if (TryResolve(formKey, out record) && type.IsInstanceOfType(record))
        {
            return true;
        }
        record = null;
        return false;
    }

    private ILinkCache Open(ModPath master)
    {
        var mod = ModFactory<IModGetter>.Importer(
            master,
            _release,
            new BinaryReadParameters
            {
                FileSystem = _fileSystem,
                MasterFlagsLookup = new LoadOrder<IModMasterStyledGetter>(MasterFlagsFor(master))
            });
        return mod.ToUntypedImmutableLinkCache();
    }

    /// <summary>
    /// A master can have masters of its own that the mod being read does not list.
    /// Opening it needs their styles too, so any that are missing are read from their files in the data folder.
    /// </summary>
    private IReadOnlyList<IModMasterStyledGetter> MasterFlagsFor(ModPath master)
    {
        if (!_separateMasterLoadOrders) return _masterFlags;

        var header = ModHeaderFrame.FromPath(master, _release, _fileSystem);
        var masters = MasterReferenceCollection.FromModHeader(master.ModKey, header);
        List<IModMasterStyledGetter>? added = null;
        foreach (var masterOfMaster in masters.Masters.Select(x => x.Master))
        {
            if (_masterFlagKeys.Contains(masterOfMaster)) continue;
            var path = new ModPath(masterOfMaster, Path.Combine(_dataFolder, masterOfMaster.FileName));
            if (!_fileSystem.File.Exists(path.Path))
            {
                throw new MissingModException(
                    path,
                    $"{masterOfMaster}, a master of {master.ModKey}, was not found in the data folder, the load order or the known masters. " +
                    $"Its master style is needed to open {master.ModKey}, which a record lookup needed.");
            }
            added ??= new();
            added.Add(KeyedMasterStyle.FromPath(path, _release, _fileSystem));
        }
        return added == null ? _masterFlags : _masterFlags.Concat(added).ToArray();
    }
}
