using System.Collections.Concurrent;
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
    private readonly IReadOnlyList<ModPath> _masters;
    private readonly IReadOnlyList<IModMasterStyledGetter> _masterFlags;
    private readonly ConcurrentDictionary<ModKey, Lazy<ILinkCache>> _caches = new();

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
        _masters = masters;
        _masterFlags = masterFlags;
    }

    /// <summary>
    /// Resolves a record from the masters, looking in the mod that the FormKey originates from first.
    /// If it's not there (an injected record, or the origin isn't a master on disk), falls back to the
    /// winning override: the remaining masters are checked from the end of the load order backward.
    /// Masters are opened only as they're reached.
    /// </summary>
    public bool TryResolve(FormKey formKey, Type type, [MaybeNullWhen(false)] out IMajorRecordGetter record)
    {
        var origin = _masters.FirstOrDefault(x => x.ModKey == formKey.ModKey);
        if (origin != null
            && Get(origin).TryResolve(formKey, type, out record))
        {
            return true;
        }

        for (int i = _masters.Count - 1; i >= 0; i--)
        {
            var master = _masters[i];
            if (master.ModKey == formKey.ModKey) continue;
            if (Get(master).TryResolve(formKey, type, out record))
            {
                return true;
            }
        }

        record = null;
        return false;
    }

    private ILinkCache Get(ModPath master)
    {
        return _caches.GetOrAdd(
            master.ModKey,
            _ => new Lazy<ILinkCache>(() => Open(master))).Value;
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
        if (!GameConstants.Get(_release).SeparateMasterLoadOrders) return _masterFlags;

        var listed = new HashSet<ModKey>(_masterFlags.Select(x => x.ModKey));
        var ret = _masterFlags.ToList();
        var header = ModHeaderFrame.FromPath(master, _release, _fileSystem);
        var masters = MasterReferenceCollection.FromModHeader(master.ModKey, header);
        foreach (var masterOfMaster in masters.Masters.Select(x => x.Master))
        {
            if (!listed.Add(masterOfMaster)) continue;
            var path = new ModPath(masterOfMaster, Path.Combine(_dataFolder, masterOfMaster.FileName));
            if (!_fileSystem.File.Exists(path.Path))
            {
                throw new MissingModException(
                    path,
                    $"{masterOfMaster}, a master of {master.ModKey}, was not found in the data folder, the load order or the known masters. " +
                    $"Its master style is needed to open {master.ModKey}, which a record lookup needed.");
            }
            ret.Add(KeyedMasterStyle.FromPath(path, _release, _fileSystem));
        }
        return ret;
    }
}
