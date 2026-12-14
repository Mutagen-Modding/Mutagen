using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration whose major record can be rebuilt from its subgroups when a plugin carries them without the record.
/// </summary>
internal interface ISubgroupRegistration
{
    /// <summary>Group types of the subgroups that belong to the record.</summary>
    IReadOnlyCollection<int> SubgroupTypes { get; }

    void ParseSubgroups(MutagenFrame frame, IMajorRecord record);
}
