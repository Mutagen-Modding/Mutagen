using Mutagen.Bethesda.Plugins.Internals;
using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda.Plugins.Utility;

/// <summary>
/// A static class encapsulating the job of creating a new Major Record in a generic context
/// </summary>
/// <typeparam name="TMajor">
/// Type of Major Record to instantiate.  Can be the direct class, or one of its interfaces.
/// </typeparam>
public static class MajorRecordInstantiator<TMajor>
    where TMajor : IMajorRecordGetter
{
    /// <summary>
    /// Function to call to retrieve a new Major Record of type T
    /// </summary>
    public static readonly Func<FormKey, GameRelease, TMajor> Activator;

    static MajorRecordInstantiator()
    {
        Warmup.Init();
        var instantiator = RegistrationCapability.Get<IMajorRecordInstantiator>(typeof(TMajor));
        Activator = (formKey, release) => (TMajor)instantiator.Instantiate(formKey, release);
    }
}
    
/// <summary>
/// A static class encapsulating the job of creating a new Major Record in a generic context
/// </summary>
public static class MajorRecordInstantiator
{
    /// <summary>
    /// Function to call to retrieve a new Major Record of type T
    /// </summary>
    public static IMajorRecord Activator(FormKey formKey, GameRelease release, Type recordType)
    {
        return RegistrationCapability.Get<IMajorRecordInstantiator>(recordType).Instantiate(formKey, release);
    }
}
