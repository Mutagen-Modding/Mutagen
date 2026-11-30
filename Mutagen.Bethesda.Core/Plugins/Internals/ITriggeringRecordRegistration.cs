namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration whose object is introduced by exactly one record type.
/// </summary>
internal interface ITriggeringRecordRegistration
{
    RecordType TriggeringRecordType { get; }
}
