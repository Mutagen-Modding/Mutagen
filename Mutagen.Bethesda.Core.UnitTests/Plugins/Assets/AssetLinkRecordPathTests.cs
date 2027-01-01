using Mutagen.Bethesda.Assets;
using Mutagen.Bethesda.Plugins.Assets;
using Noggog;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins.Assets;

public class AssetLinkRecordPathTests
{
    public class TestSoundAssetType : IAssetType
    {
        public static IAssetType Instance { get; } = new TestSoundAssetType();
        public string BaseFolder => "Sound";
        public IEnumerable<string> FileExtensions => [".wav", ".xwm"];
    }

    public class TestMusicAssetType : IAssetType
    {
        public static IAssetType Instance { get; } = new TestMusicAssetType();
        public string BaseFolder => "Music";
        public IEnumerable<string> FileExtensions => [".wav", ".xwm"];
    }

    [Theory]
    // No drive, but rooted on Windows
    [InlineData(@"\Raider\F_Legs.nif", @"Meshes\Raider\F_Legs.nif")]
    [InlineData("/Raider/F_Legs.nif", @"Meshes\Raider\F_Legs.nif")]
    [InlineData(@"\meshes\Raider\F_Legs.nif", @"meshes\Raider\F_Legs.nif")]
    [InlineData(@"\Data\Meshes\Raider\F_Legs.nif", @"Meshes\Raider\F_Legs.nif")]
    // The author's own folders
    [InlineData(@"C:\Games\Mod Organizer 2\mods\Extended-Cut\meshes\EC\house.nif", @"meshes\EC\house.nif")]
    [InlineData(@"C:\Skyrim\Data\Meshes\Clutter\MyMesh.nif", @"Meshes\Clutter\MyMesh.nif")]
    [InlineData(@"C:\Data\MyMod\meshes\Clutter\MyMesh.nif", @"meshes\Clutter\MyMesh.nif")]
    [InlineData(@"C:\Downloads\MyMesh.nif", @"Meshes\Downloads\MyMesh.nif")]
    // Data folder without the base folder after it
    [InlineData(@"Data\Clutter\MyMesh.nif", @"Clutter\MyMesh.nif")]
    [InlineData(@"Meshes\MyMod\Data\MyMesh.nif", @"Meshes\MyMod\Data\MyMesh.nif")]
    [InlineData(@"Meshes\Data", @"Meshes\Data")]
    [InlineData(@"Data\\Clutter\MyMesh.nif", @"Clutter\MyMesh.nif")]
    public void Model(string path, string expected) => Check<TestAssetType>(path, expected);

    [Theory]
    [InlineData(@"data\dwarvencenturion\attack\back\attack_back_01.wav", @"dwarvencenturion\attack\back\attack_back_01.wav")]
    [InlineData(@"data\Music\MunkySpunk\CBT_Water.xwm", @"Music\MunkySpunk\CBT_Water.xwm")]
    [InlineData(@"data\meshes\actors\Fsm\weapons\FX_Swing.xwm", @"meshes\actors\Fsm\weapons\FX_Swing.xwm")]
    public void Sound(string path, string expected) => Check<TestSoundAssetType>(path, expected);

    [Theory]
    [InlineData(@"Data\Sound\SouthOfTheSea.esm\LetheSounds.wav", @"Sound\SouthOfTheSea.esm\LetheSounds.wav")]
    public void Music(string path, string expected) => Check<TestMusicAssetType>(path, expected);

    // As record overlays, binary parsing and copying make links
    private static void Check<TAssetType>(string path, string expected)
        where TAssetType : class, IAssetType
    {
        var getter = new AssetLinkGetter<TAssetType>(path);
        var set = new AssetLink<TAssetType>();
        set.GivenPath = path;

        foreach (var link in new IAssetLinkGetter[] { getter, new AssetLink<TAssetType>(path), set, getter.AsSetter(), set.ShallowClone() })
        {
            link.GivenPath.ShouldBe(path);
            link.DataRelativePath.Path.ShouldBe(IFileSystemExt.CleanDirectorySeparators(expected));
        }
    }
}
