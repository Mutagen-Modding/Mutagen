using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda.Plugins.Internals;

/// <summary>
/// A registration that creates new instances of its major record.
/// </summary>
internal interface IMajorRecordInstantiator
{
    IMajorRecord Instantiate(FormKey formKey, GameRelease release);
}
