using Mutagen.Bethesda.Assets;
using Mutagen.Bethesda.Fallout4.Assets;

namespace Mutagen.Bethesda.Fallout4;

internal partial class Fallout4GameModule
{
    public IReadOnlyList<IAssetType> AssetTypes { get; } =
    [
        Fallout4BehaviorAssetType.Instance,
        Fallout4DeformedModelAssetType.Instance,
        Fallout4InterfaceAssetType.Instance,
        Fallout4MaterialAssetType.Instance,
        Fallout4ModelAssetType.Instance,
        Fallout4MusicAssetType.Instance,
        Fallout4ProgramAssetType.Instance,
        Fallout4SoundAssetType.Instance,
        Fallout4TextureAssetType.Instance,
    ];
}
