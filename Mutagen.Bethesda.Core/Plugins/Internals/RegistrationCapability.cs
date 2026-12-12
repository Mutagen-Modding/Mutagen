using System.Diagnostics.CodeAnalysis;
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
        return GetRegistration(type) as TCapability
            ?? throw new ArgumentException($"The registration of {type} does not implement {typeof(TCapability).Name}", nameof(type));
    }

    /// <summary>
    /// Gets a capability that only some generated registrations implement.
    /// </summary>
    /// <returns>Whether the registration of the type implements the capability.</returns>
    /// <exception cref="ArgumentException">The type is not registered in Loqui.</exception>
    public static bool TryGet<TCapability, TType>([MaybeNullWhen(false)] out TCapability capability)
        where TCapability : class
    {
        capability = GetRegistration(typeof(TType)) as TCapability;
        return capability != null;
    }

    private static ILoquiRegistration GetRegistration(Type type)
    {
        // A lookup made before the protocols are registered leaves the registry incomplete for good.
        Warmup.Init();
        if (!LoquiRegistration.TryGetRegister(type, out var registration))
        {
            throw new ArgumentException($"{type} is not registered in Loqui", nameof(type));
        }
        return registration;
    }
}
