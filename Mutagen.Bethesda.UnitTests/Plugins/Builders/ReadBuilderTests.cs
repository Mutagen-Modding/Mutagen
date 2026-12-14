using System.IO.Abstractions;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Exceptions;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;
using Mutagen.Bethesda.Testing.AutoData;
using Noggog;
using Noggog.Testing.Extensions;
using Shouldly;
using Fo4 = Mutagen.Bethesda.Fallout4;

namespace Mutagen.Bethesda.UnitTests.Plugins.Builders;

public class ReadBuilderTests
{
    [Theory, MutagenAutoData]
    public void SeparatedNoMasterNoDataFolderWithHeaderMasters(
        IFileSystem fileSystem,
        ModKey modKey,
        DirectoryPath existingDir)
    {
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        var modPath = Path.Combine(existingDir, mod.ModKey.FileName);
        mod.WriteToBinary(modPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLoadOrderFromHeaderMasters()
            .WithNoDataFolder()
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldBeEmpty();
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedNoDataFolderWithHeaderMasters(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey modKey,
        DirectoryPath existingDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        try
        {
            var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
                .FromPath(modPath)
                .WithLoadOrderFromHeaderMasters()
                .WithNoDataFolder()
                .WithFileSystem(fileSystem)
                .Mutable()
                .Construct();
        }
        catch (Exception e)
        {
            if ((e as RecordException)?.InnerException is not MissingModMappingException)
            {
                throw new Exception();
            }
        }
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedNoMasterNoLoadOrder(
        IFileSystem fileSystem,
        ModKey modKey,
        DirectoryPath existingDir)
    {
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        var modPath = Path.Combine(existingDir, mod.ModKey.FileName);
        mod.WriteToBinary(modPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldBeEmpty();
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedNoLoadOrder(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey modKey,
        DirectoryPath existingDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        try
        {
            var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
                .FromPath(modPath)
                .WithNoLoadOrder()
                .WithFileSystem(fileSystem)
                .Mutable()
                .Construct();
        }
        catch (Exception e)
        {
            if ((e as RecordException)?.InnerException is not MissingModMappingException)
            {
                throw new Exception();
            }
        }
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedDataFolder(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var masterPath = Path.Combine(existingDataDir, masterMod.FileName);
        master.WriteToBinary(masterPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterMod);
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedDataFolderMissingMaster(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();
        
        try
        {
            var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
                .FromPath(modPath)
                .WithLoadOrderFromHeaderMasters()
                .WithDataFolder(existingDataDir)
                .WithFileSystem(fileSystem)
                .Mutable()
                .Construct();
        }
        catch (Exception e)
        {
            if ((e as RecordException)?.InnerException is not MissingModMappingException)
            {
                throw new Exception();
            }
        }
    }
    
    [Theory, MutagenAutoData]
    public void SeparatedDataFolderMissingUnrelated(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey unrelatedModKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var unrelated = new StarfieldMod(unrelatedModKey, StarfieldRelease.Starfield);
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var masterPath = Path.Combine(existingDataDir, masterMod.FileName);
        master.WriteToBinary(masterPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLoadOrder(masterMod, unrelatedModKey, modKey)
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterMod);
    }

    [Theory, MutagenAutoData]
    public void KnownMasterTests(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey masterMod2,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var masterPath = Path.Combine(existingDataDir, masterMod.FileName);
        master.WriteToBinary(masterPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });
        
        var master2 = new StarfieldMod(masterMod2, StarfieldRelease.Starfield);
        var master2Weapon = master2.Weapons.AddNew();
        
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        mod.Weapons.GetOrAddAsOverride(master2Weapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(masterMod, masterMod2)
            .WithDataFolder(existingDataDir)
            .WithKnownMasters(master2)
            .WithFileSystem(fileSystem)
            .Write();

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLoadOrder(masterMod, masterMod2)
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .WithKnownMasters(master2)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterMod, masterMod2);
    }

    [Theory, MutagenAutoData]
    public void OnlyKnownMasterTests(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey masterMod2,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var master2 = new StarfieldMod(masterMod2, StarfieldRelease.Starfield);
        var master2Weapon = master2.Weapons.AddNew();

        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        mod.Weapons.GetOrAddAsOverride(master2Weapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithNoLoadOrder()
            .WithKnownMasters(master, master2)
            .WithFileSystem(fileSystem)
            .Write();

        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .WithKnownMasters(master, master2)
            .Mutable()
            .Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterMod, masterMod2);
    }

    [Theory, MutagenAutoData]
    public void SeparatedWithLinkCache(
        IFileSystem fileSystem,
        ModKey masterMod,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        // Create and write master mod
        var master = new StarfieldMod(masterMod, StarfieldRelease.Starfield);
        var masterWeapon = master.Weapons.AddNew();
        var masterPath = Path.Combine(existingDataDir, masterMod.FileName);
        master.WriteToBinary(masterPath, new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        });

        // Create and write plugin mod that references master
        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDataDir, mod.ModKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        // Load master mod as overlay
        using var masterOverlay = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(masterPath)
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Construct();

        // Create LinkCache from master mod
        var linkCache = new[] { masterOverlay }.ToImmutableLinkCache();

        // Import plugin mod using LinkCache instead of WithLoadOrder
        var reimport = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLinkCache(linkCache)
            .WithFileSystem(fileSystem)
            .Mutable()
            .Construct();

        // Verify master references are correct
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterMod);

        // Verify we can access the overridden weapon
        reimport.Weapons.Count.ShouldBe(1);
        reimport.Weapons.First().FormKey.ShouldBe(masterWeapon.FormKey);
    }

    private record MasterOfMasterSetup(
        string ModPath,
        IWeaponGetter MasterWeapon,
        IWeaponGetter ModWeapon,
        IWeaponGetter MasterOfMasterWeapon,
        FormKey InjectedFormKey);

    /// <summary>
    /// Writes a chain where the read mod lists only its master,
    /// and that master has masters of its own that the read mod does not list: <br />
    /// baseMaster (Full) and masterOfMaster (given style) &lt;- master &lt;- mod
    /// </summary>
    private static MasterOfMasterSetup WriteMasterOfMasterChain(
        IFileSystem fileSystem,
        DirectoryPath existingDataDir,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        MasterStyle masterOfMasterStyle,
        bool writeMasterOfMaster = true)
    {
        var writeParams = new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        };

        var baseMaster = new StarfieldMod(baseMasterKey, StarfieldRelease.Starfield)
        {
            IsMaster = true,
        };
        var baseWeapon = baseMaster.Weapons.AddNew();
        baseMaster.WriteToBinary(Path.Combine(existingDataDir, baseMasterKey.FileName), writeParams);

        var masterOfMaster = new StarfieldMod(masterOfMasterKey, StarfieldRelease.Starfield);
        switch (masterOfMasterStyle)
        {
            case MasterStyle.Full:
                masterOfMaster.IsMaster = true;
                break;
            case MasterStyle.Medium:
                masterOfMaster.IsMediumMaster = true;
                break;
            case MasterStyle.Small:
                masterOfMaster.IsSmallMaster = true;
                break;
        }
        var masterOfMasterWeapon = masterOfMaster.Weapons.AddNew();
        if (writeMasterOfMaster)
        {
            masterOfMaster.WriteToBinary(Path.Combine(existingDataDir, masterOfMasterKey.FileName), writeParams);
        }

        var master = new StarfieldMod(masterKey, StarfieldRelease.Starfield)
        {
            IsMaster = true,
        };
        master.Weapons.GetOrAddAsOverride(baseWeapon);
        master.Weapons.GetOrAddAsOverride(masterOfMasterWeapon);
        var masterWeapon = master.Weapons.AddNew();
        masterWeapon.EditorID = "MasterWeapon";
        // Injected: claims masterOfMaster as its origin, but only exists in master
        var injected = new Weapon(new FormKey(masterOfMasterKey, 0x123), StarfieldRelease.Starfield)
        {
            EditorID = "InjectedWeapon"
        };
        master.Weapons.Add(injected);
        master.BeginWrite
            .ToPath(Path.Combine(existingDataDir, masterKey.FileName))
            .WithLoadOrder(baseMaster, masterOfMaster)
            .WithFileSystem(fileSystem)
            .Write();

        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modWeapon = mod.Weapons.AddNew();
        var modPath = Path.Combine(existingDataDir, modKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        return new MasterOfMasterSetup(modPath, masterWeapon, modWeapon, masterOfMasterWeapon, injected.FormKey);
    }

    private static void ReadWithUnlistedMasterOfMaster(
        IFileSystem fileSystem,
        DirectoryPath existingDataDir,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        MasterStyle masterOfMasterStyle)
    {
        var setup = WriteMasterOfMasterChain(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            masterOfMasterStyle);

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(setup.ModPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .WithKnownMasters(Array.Empty<IModMasterStyledGetter>());
        using var reimport = builder.Construct();

        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterKey);
        reimport.Weapons.Select(x => x.FormKey)
            .ShouldBe(new[] { setup.MasterWeapon.FormKey, setup.ModWeapon.FormKey }, ignoreOrder: true);

        // The mod's own master is opened from the data folder once a lookup needs it
        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        masters.TryResolve(setup.MasterWeapon.FormKey, typeof(IWeaponGetter), out var resolved)
            .ShouldBeTrue();
        ((IWeaponGetter)resolved!).EditorID.ShouldBe("MasterWeapon");

        // The master's override of its own master's weapon decodes to the right FormKey,
        // so the master-of-master's style was read correctly
        masters.TryResolve(setup.MasterOfMasterWeapon.FormKey, typeof(IWeaponGetter), out _)
            .ShouldBeTrue();

        // The read mod's own master style lookup is unchanged: only its listed masters
        builder._param.Params.MasterFlagsLookup!.Items.Select(x => x.ModKey)
            .ShouldEqualEnumerable(masterKey);
    }

    [Theory, MutagenAutoData]
    public void MastersOwnMediumMasterNotListedByMod(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        ReadWithUnlistedMasterOfMaster(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Medium);
    }

    [Theory, MutagenAutoData]
    public void MastersOwnSmallMasterNotListedByMod(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        ReadWithUnlistedMasterOfMaster(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Small);
    }

    [Theory, MutagenAutoData]
    public void MastersOwnMasterNotListedByModMutable(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var setup = WriteMasterOfMasterChain(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Medium);

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(setup.ModPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .Mutable();
        var reimport = builder.Construct();
        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterKey);
        reimport.Weapons.Count.ShouldBe(2);

        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        masters.TryResolve(setup.MasterWeapon.FormKey, typeof(IWeaponGetter), out var resolved)
            .ShouldBeTrue();
        ((IWeaponGetter)resolved!).EditorID.ShouldBe("MasterWeapon");
    }

    [Theory, MutagenAutoData]
    public void MastersOwnMasterFromKnownMasters(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        // The master's own master is not in the data folder, but is provided as a known master
        var setup = WriteMasterOfMasterChain(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Medium,
            writeMasterOfMaster: false);

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(setup.ModPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .WithKnownMasters(new KeyedMasterStyle(masterOfMasterKey, MasterStyle.Medium));
        using var reimport = builder.Construct();

        reimport.Weapons.Count.ShouldBe(2);
        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        masters.TryResolve(setup.MasterWeapon.FormKey, typeof(IWeaponGetter), out _)
            .ShouldBeTrue();
    }

    [Theory, MutagenAutoData]
    public void MastersOwnMasterMissingEverywhereDoesNotBlockRead(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        // The master's own master is in neither the data folder nor the known masters.
        // Reading the mod only needs its own masters, so it still works
        var setup = WriteMasterOfMasterChain(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Medium,
            writeMasterOfMaster: false);

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(setup.ModPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .WithKnownMasters(Array.Empty<IModMasterStyledGetter>());
        using var reimport = builder.Construct();

        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterKey);
        reimport.Weapons.Count.ShouldBe(2);

        // Only a lookup that needs the master fails, naming both files
        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        var ex = Should.Throw<MissingModException>(() =>
            masters.TryResolve(setup.MasterWeapon.FormKey, typeof(IWeaponGetter), out _));
        ex.Message.ShouldContain(masterOfMasterKey.FileName.ToString());
        ex.Message.ShouldContain(masterKey.FileName.ToString());
    }

    [Theory, MutagenAutoData]
    public void InjectedRecordFallsBackToWinningOverride(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var setup = WriteMasterOfMasterChain(
            fileSystem, existingDataDir,
            baseMasterKey, masterOfMasterKey, masterKey, modKey,
            MasterStyle.Medium);

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(setup.ModPath)
            .WithLoadOrderFromHeaderMasters()
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem)
            .WithKnownMasters(Array.Empty<IModMasterStyledGetter>());
        using var reimport = builder.Construct();

        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        masters.TryResolve(setup.InjectedFormKey, typeof(IWeaponGetter), out var resolved)
            .ShouldBeTrue();
        ((IWeaponGetter)resolved!).EditorID.ShouldBe("InjectedWeapon");
    }

    [Theory, MutagenAutoData]
    public void MastersOwnMasterMissingDoesNotAffectNonSeparatedGames(
        IFileSystem fileSystem,
        ModKey baseMasterKey,
        ModKey masterOfMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        // Games without separated master load orders don't need master styles,
        // so a master whose own master is missing still opens, as before
        var baseMaster = new Fo4.Fallout4Mod(baseMasterKey, Fo4.Fallout4Release.Fallout4);
        var baseWeapon = baseMaster.Weapons.AddNew();
        baseMaster.BeginWrite
            .ToPath(Path.Combine(existingDataDir, baseMasterKey.FileName))
            .WithNoLoadOrder()
            .WithFileSystem(fileSystem)
            .Write();

        // Not written to the data folder
        var masterOfMaster = new Fo4.Fallout4Mod(masterOfMasterKey, Fo4.Fallout4Release.Fallout4);
        var masterOfMasterWeapon = masterOfMaster.Weapons.AddNew();

        var master = new Fo4.Fallout4Mod(masterKey, Fo4.Fallout4Release.Fallout4);
        master.Weapons.GetOrAddAsOverride(baseWeapon);
        master.Weapons.GetOrAddAsOverride(masterOfMasterWeapon);
        var masterWeapon = master.Weapons.AddNew();
        master.BeginWrite
            .ToPath(Path.Combine(existingDataDir, masterKey.FileName))
            .WithLoadOrder(baseMaster, masterOfMaster)
            .WithFileSystem(fileSystem)
            .Write();

        var mod = new Fo4.Fallout4Mod(modKey, Fo4.Fallout4Release.Fallout4);
        mod.Weapons.GetOrAddAsOverride(masterWeapon);
        var modPath = Path.Combine(existingDataDir, modKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master)
            .WithFileSystem(fileSystem)
            .Write();

        var builder = Fo4.Fallout4Mod.Create(Fo4.Fallout4Release.Fallout4)
            .FromPath(modPath)
            .WithLoadOrder(baseMasterKey, masterKey, modKey)
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem);
        using var reimport = builder.Construct();

        reimport.MasterReferences.Select(x => x.Master)
            .ShouldEqualEnumerable(masterKey);
        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();
        masters.TryResolve(masterWeapon.FormKey, typeof(Fo4.IWeaponGetter), out _)
            .ShouldBeTrue();
    }

    [Theory, MutagenAutoData]
    public void WrongTypeLookupDoesNotOpenOtherMasters(
        IFileSystem fileSystem,
        ModKey masterOfMasterKey,
        ModKey brokenMasterKey,
        ModKey masterKey,
        ModKey modKey,
        DirectoryPath existingDataDir)
    {
        var writeParams = new BinaryWriteParameters()
        {
            FileSystem = fileSystem
        };

        // Can be opened
        var master = new StarfieldMod(masterKey, StarfieldRelease.Starfield)
        {
            IsMaster = true,
        };
        var masterWeapon = master.Weapons.AddNew();
        master.WriteToBinary(Path.Combine(existingDataDir, masterKey.FileName), writeParams);

        // Can't be opened: its own master is not written anywhere
        var masterOfMaster = new StarfieldMod(masterOfMasterKey, StarfieldRelease.Starfield)
        {
            IsMediumMaster = true,
        };
        var masterOfMasterWeapon = masterOfMaster.Weapons.AddNew();
        var brokenMaster = new StarfieldMod(brokenMasterKey, StarfieldRelease.Starfield)
        {
            IsMaster = true,
        };
        brokenMaster.Weapons.GetOrAddAsOverride(masterOfMasterWeapon);
        brokenMaster.BeginWrite
            .ToPath(Path.Combine(existingDataDir, brokenMasterKey.FileName))
            .WithLoadOrder(masterOfMaster)
            .WithFileSystem(fileSystem)
            .Write();

        var mod = new StarfieldMod(modKey, StarfieldRelease.Starfield);
        mod.Weapons.AddNew();
        var modPath = Path.Combine(existingDataDir, modKey.FileName);
        mod.BeginWrite
            .ToPath(modPath)
            .WithLoadOrder(master, brokenMaster)
            .WithFileSystem(fileSystem)
            .Write();

        var builder = StarfieldMod.Create(StarfieldRelease.Starfield)
            .FromPath(modPath)
            .WithLoadOrder(masterKey, brokenMasterKey)
            .WithDataFolder(existingDataDir)
            .WithFileSystem(fileSystem);
        using var reimport = builder.Construct();

        var masters = builder._param.Params.MasterLinkCaches;
        masters.ShouldNotBeNull();

        // Found in its origin as a weapon, so asking for an armor is a plain miss
        // rather than a search that would open (and fail on) the broken master
        masters.TryResolve(masterWeapon.FormKey, typeof(IArmorGetter), out _)
            .ShouldBeFalse();
        masters.TryResolve(masterWeapon.FormKey, typeof(IWeaponGetter), out _)
            .ShouldBeTrue();
    }
}
