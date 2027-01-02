using System.IO.Abstractions;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Starfield;
using Mutagen.Bethesda.Testing.AutoData;
using Noggog;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Starfield;

public class PackageInputNameTests
{
    // A package that uses a template has no procedure tree, so its input names directly follow XNAM
    [Theory, MutagenModAutoData(GameRelease.Starfield)]
    public void TemplateBasedPackageInputNamesRoundTrip(
        IFileSystem fileSystem,
        DirectoryPath existingDirectory,
        DirectoryPath existingRewriteDirectory,
        StarfieldMod mod)
    {
        var template = mod.Packages.AddNew();
        var package = mod.Packages.AddNew();
        package.PackageTemplate.SetTo(template);
        package.PackageGroup = Package.Group.Patrol;
        package.Data[1] = new PackageDataBool { Data = true, Name = "First input", Flags = APackageData.Flag.Public };
        package.Data[2] = new PackageDataFloat { Data = 2f };
        package.Data[3] = new PackageDataInt { Data = 3, Name = "Third input" };
        package.OnBegin = new PackageEvent();

        var path = new ModPath(mod.ModKey, Path.Combine(existingDirectory, mod.ModKey.FileName));
        mod.BeginWrite
            .ToPath(path)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Write();

        using var overlay = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(path)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Construct();
        ShouldHoldTheNames(overlay, package.FormKey);

        var imported = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(path)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();
        ShouldHoldTheNames(imported, package.FormKey);

        var rewritePath = new ModPath(mod.ModKey, Path.Combine(existingRewriteDirectory, mod.ModKey.FileName));
        overlay.BeginWrite
            .ToPath(rewritePath)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Write();
        fileSystem.File.ReadAllBytes(rewritePath).ShouldBe(fileSystem.File.ReadAllBytes(path));
    }

    private static void ShouldHoldTheNames(IStarfieldModGetter mod, FormKey formKey)
    {
        var package = mod.Packages.Records.Single(x => x.FormKey == formKey);
        package.PackageGroup.ShouldBe(Package.Group.Patrol);
        package.ProcedureTree.ShouldBeEmpty();
        package.Data.Count.ShouldBe(3);
        package.Data[1].Name.ShouldBe("First input");
        package.Data[1].Flags.ShouldBe(APackageData.Flag.Public);
        package.Data[2].Name.ShouldBeNull();
        package.Data[2].Flags.ShouldBeNull();
        package.Data[3].Name.ShouldBe("Third input");
        package.Data[3].Flags.ShouldBeNull();
        package.OnBegin.ShouldNotBeNull();
    }
}
