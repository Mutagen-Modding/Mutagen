using Loqui;

namespace Mutagen.Bethesda.Plugins.Internals;

internal static class RegistrationCapability
{
    /// <summary>
    /// Gets a capability that the generated registration of a type implements.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// The type is not registered in Loqui, or its registration does not implement the capability.
    /// </exception>
    public static TCapability Get<TCapability, TType>()
        where TCapability : class
    {
        return Get<TCapability>(typeof(TType));
    }

    /// <summary>
    /// Gets a capability that the generated registration of a type implements.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// The type is not registered in Loqui, or its registration does not implement the capability.
    /// </exception>
    public static TCapability Get<TCapability>(Type type)
        where TCapability : class
    {
        if (!LoquiRegistration.TryGetRegister(type, out var registration))
        {
            throw new ArgumentException($"{type} is not registered in Loqui", nameof(type));
        }
        return registration as TCapability
            ?? throw new ArgumentException($"The registration of {type} does not implement {typeof(TCapability).Name}", nameof(type));
    }
}
