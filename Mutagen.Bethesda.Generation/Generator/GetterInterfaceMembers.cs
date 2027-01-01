using System.Collections.Concurrent;
using System.Reflection;
using Loqui;
using Mutagen.Bethesda.Generation.Modules.Aspects;
using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda.Generation.Generator;

/// <summary>
/// Looks up the member names of interfaces a generated getter interface implements,
/// so it knows which of its fields hide an inherited member. <br />
/// Covers interfaces compiled into Mutagen.Bethesda.Core and Loqui, plus the aspect interfaces,
/// some of which are generated per game and so aren't compiled anywhere the generator can see.
/// </summary>
public static class GetterInterfaceMembers
{
    public static IEnumerable<string> Lookup(string interfaceName) =>
        LookupCompiled(interfaceName).Concat(AspectInterfaceModule.GetGetterAspectMembers(interfaceName));

    private static readonly Lazy<ILookup<string, Type>> InterfacesByName = new(() =>
        new[] { typeof(IMajorRecordGetter).Assembly, typeof(ILoquiObject).Assembly }
            .SelectMany(GetLoadableTypes)
            .Where(t => t.IsInterface && t.IsPublic)
            .ToLookup(t => t.Name));

    private static readonly ConcurrentDictionary<string, IReadOnlyCollection<string>> Cache = new();

    private static IEnumerable<string> LookupCompiled(string interfaceName) => Cache.GetOrAdd(interfaceName, Resolve);

    private static IReadOnlyCollection<string> Resolve(string interfaceName)
    {
        var name = interfaceName.Trim();
        var genericIndex = name.IndexOf('<');
        if (genericIndex != -1)
        {
            name = $"{name[..genericIndex]}`{CountGenericArguments(interfaceName.Substring(genericIndex))}";
        }

        var ret = new HashSet<string>();
        foreach (var type in InterfacesByName.Value[name])
        {
            foreach (var interf in type.GetInterfaces().Prepend(type))
            {
                foreach (var member in interf.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
                {
                    if (member is MethodInfo { IsSpecialName: true }) continue;
                    ret.Add(member.Name);
                }
            }
        }
        return ret;
    }

    private static int CountGenericArguments(string genericClause)
    {
        var depth = 0;
        var count = 1;
        foreach (var c in genericClause)
        {
            switch (c)
            {
                case '<':
                    depth++;
                    break;
                case '>':
                    depth--;
                    break;
                case ',' when depth == 1:
                    count++;
                    break;
            }
        }
        return count;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t != null)!;
        }
    }
}
