using Mutagen.Bethesda.Plugins.Exceptions;
using Noggog;

namespace Mutagen.Bethesda.Assets;

public readonly struct DataRelativePath : IEquatable<DataRelativePath>, IComparable<DataRelativePath> 
{
    public static readonly string NullPath = string.Empty;
    public static readonly StringComparison PathComparison = StringComparison.OrdinalIgnoreCase;
    public static readonly StringComparer PathComparer = StringComparer.FromComparison(PathComparison);
    public const string DataDirectory = "Data";
    private static readonly string DataInfix = System.IO.Path.DirectorySeparatorChar + DataDirectory + System.IO.Path.DirectorySeparatorChar;
    private static readonly string DataInfixAlt = System.IO.Path.AltDirectorySeparatorChar + DataDirectory + System.IO.Path.AltDirectorySeparatorChar;
    private static readonly int DataPrefixLength = DataDirectory.Length + 1;

    public string Path { get; private init; }

    /// <summary>
    /// Extension of the asset
    /// </summary>
    public string Extension => System.IO.Path.GetExtension(Path);

    public bool IsNull => Path == NullPath;

    public DataRelativePath(string rawPath)
    {
        if (System.IO.Path.IsPathRooted(rawPath))
        {
            AssertHasDataDirectory(rawPath);
        }
        Path = ConvertToDataRelativePath(rawPath);
    }

    /// <summary>
    /// Converts a path as found in a record, which may be any string an author's tools left there.
    /// Never throws, unlike the constructor.
    /// </summary>
    /// <param name="recordPath">Path in Windows format, whatever the current platform</param>
    /// <param name="baseFolder">Folder the game adds to paths that do not name the Data folder</param>
    internal static DataRelativePath FromRecordPath(string recordPath, string baseFolder)
    {
        var separator = System.IO.Path.DirectorySeparatorChar;
        var path = IFileSystemExt.CleanDirectorySeparators(recordPath);
        var hasDrive = path.Length > 1 && path[1] == ':' && char.IsAsciiLetter(path[0]);
        var relative = (hasDrive ? path[2..] : path).TrimStart(separator);

        var underData = ConvertToDataRelativePath(relative);
        var hasDataFolder = underData.Length != relative.Length;
        underData = underData.TrimStart(separator);
        if (underData.StartsWith(baseFolder, PathComparison)) return new() { Path = underData };
        if (relative.StartsWith(baseFolder, PathComparison)) return new() { Path = relative };

        if (hasDrive || System.IO.Path.IsPathFullyQualified(path))
        {
            var index = relative.IndexOf($"{separator}{baseFolder}{separator}", PathComparison);
            if (index != -1) return new() { Path = relative[(index + 1)..] };
        }

        return new() { Path = hasDataFolder ? underData : System.IO.Path.Join(baseFolder, relative) };
    }

    private static bool HasDataDirectory(string filePath)
    {
        var dir = System.IO.Path.GetDirectoryName(filePath);
        while (dir != null)
        {
            var name = System.IO.Path.GetFileName(dir);
            if (name.Equals(DataDirectory, PathComparison))
            {
                return true;
            }

            dir = System.IO.Path.GetDirectoryName(dir);
        }

        return false;
    }

    private static void AssertHasDataDirectory(FilePath filePath)
    {
        if (HasDataDirectory(filePath.Path)) return;

        throw new AssetPathMisalignedException(filePath.Path, "Absolute path did not have Data folder within it.");
    }

    private static string ConvertToDataRelativePath(ReadOnlySpan<char> inputPath)
    {
        Span<char> mySpan = stackalloc char[inputPath.Length];
        inputPath.CopyTo(mySpan);
        IFileSystemExt.CleanDirectorySeparators(mySpan);
        
        ReadOnlySpan<char> path = mySpan;
        
        // Reduce all absolute paths to the path under data directory
        if (path.Contains(System.IO.Path.VolumeSeparatorChar))
        {
            var dataDirectoryIndex = path.IndexOf(DataInfix, PathComparison);
            if (dataDirectoryIndex != -1)
            {
                path = path[(dataDirectoryIndex + DataInfix.Length)..];
            }
            else
            {
                dataDirectoryIndex = path.IndexOf(DataInfixAlt, PathComparison);
                if (dataDirectoryIndex != -1)
                {
                    path = path[(dataDirectoryIndex + DataInfixAlt.Length)..];
                }
            }
        }

        path = path
            .TrimStart(System.IO.Path.DirectorySeparatorChar)
            .TrimStart(System.IO.Path.AltDirectorySeparatorChar);

        if (TryLocateDataTrimIndex(path, out var index))
        {
            path = path[index..];
        }

        return path.ToString();
    }

    private static bool TryLocateDataTrimIndex(ReadOnlySpan<char> path, out int index)
    {
        index = 0;
        while (path.Length > index)
        {
            var shiftIndex = path.Slice(index).IndexOf(DataDirectory, PathComparison);
            if (shiftIndex == -1) return false;
            index += shiftIndex;
            if (EnclosedByDirectoryPaths(path, index))
            {
                index = DataPrefixLength + index;
                return true;
            }
            else
            {
                index = DataPrefixLength + index;
            }
        }

        return false;
    }

    private static bool EnclosedByDirectoryPaths(ReadOnlySpan<char> path, int index)
    {
        if (index != 0)
        {
            var charBefore = path[index - 1];
            if (charBefore != System.IO.Path.DirectorySeparatorChar
                && charBefore != System.IO.Path.AltDirectorySeparatorChar)
            {
                return false;
            }
        }
        
        var indexAfter = index + DataDirectory.Length;
        return indexAfter < path.Length
            && (path[indexAfter] == System.IO.Path.DirectorySeparatorChar
                || path[indexAfter] == System.IO.Path.AltDirectorySeparatorChar);
    }

    public override string ToString()
    {
        return Path;
    }

    public override int GetHashCode()
    {
        return Path.GetHashCode(PathComparison);
    }

    public override bool Equals(object? obj)
    {
        return obj is DataRelativePath other && Equals(other);
    }

    public bool Equals(DataRelativePath other)
    {
        return PathComparer.Equals(Path, other.Path);
    }

    public int CompareTo(DataRelativePath other)
    {
        return PathComparer.Compare(Path, other.Path);
    }

    public static bool operator ==(DataRelativePath lhs, DataRelativePath rhs)
    {
        return lhs.Equals(rhs);
    }

    public static bool operator !=(DataRelativePath lhs, DataRelativePath rhs)
    {
        return !lhs.Equals(rhs);
    }

    public static implicit operator DataRelativePath(FileInfo info)
    {
        return new FilePath(info.FullName);
    }

    public static implicit operator DataRelativePath(string path)
    {
        return new DataRelativePath(path);
    }

    public static implicit operator DataRelativePath(FilePath path)
    {
        return new DataRelativePath(path);
    }
}
