namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration whose objects are stored in groups labeled with a single record type.
/// </summary>
internal interface IGrupRecordRegistration
{
    RecordType GrupRecordType { get; }
}
