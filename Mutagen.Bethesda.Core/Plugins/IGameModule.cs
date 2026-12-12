using Loqui;
using Mutagen.Bethesda.Assets;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Cache.Internals;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Plugins.Records.Mapping;

namespace Mutagen.Bethesda.Plugins;

/// <summary>
/// A game's statically linked registrations, generated alongside its records.
/// </summary>
internal interface IGameModule
{
    GameCategory Category { get; }

    /// <summary>The game's Loqui protocol.</summary>
    IProtocolRegistration Protocol { get; }

    ILoquiRegistration ModRegistration { get; }

    IInterfaceMapping CreateAspectInterfaceMapping();

    IInterfaceMapping CreateLinkInterfaceMapping();

    IInterfaceMapping CreateInheritingInterfaceMapping();

    IInterfaceMapping CreateIsolatedAbstractInterfaceMapping();

    IOverrideMaskRegistration CreateOverrideMaskRegistration();

    IReadOnlyList<IAssetType> AssetTypes { get; }

    /// <summary>The disposable getter interface of the game's mod overlay.</summary>
    Type ModDisposableGetterType { get; }

    IMod CreateMod(ModKey modKey, GameRelease release, float? headerVersion, bool? forceUseLowerFormIDRanges);

    IMod ImportMod(ModPath path, GameRelease release, BinaryReadParameters? param);

    IModDisposeGetter ImportModOverlay(ModPath path, GameRelease release, BinaryReadParameters? param);

    /// <summary>Presents overlays of a mod's split files as one mod.</summary>
    IModDisposeGetter CreateMultiModOverlay(
        ModKey modKey,
        IReadOnlyList<IModDisposeGetter> overlays,
        IReadOnlyList<IMasterReferenceGetter> mergedMasters);
}
