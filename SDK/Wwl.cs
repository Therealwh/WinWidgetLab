using System.IO.Compression;
using System.Security.Cryptography;

namespace WinWidgetLab.Sdk;

public sealed record Manifest(string Id, string Name, string Description, string Author, string Kind,
    string Accent, string Version, string MinEngine, string Text = "");

public sealed record Package(Manifest Manifest, byte[]? Module, string Sha256);

public static class Wwl
{
    internal const int MaxManifest = 64 * 1024, MaxModule = 8 * 1024 * 1024;
    private const int MaxArchive = 9 * 1024 * 1024;
    private const string JsonFile = "manifest.json", ModuleFile = "GlassDeskModule.dll";

    public static Package Read(string path)
    {
        CheckExtension(path);
        byte[] bytes = ReadBounded(path, MaxArchive);
        var (json, module) = CheckedZip.Read(bytes);
        var manifest = ManifestReader.Parse(json, module != null);
        return new Package(manifest, module, Convert.ToHexString(SHA256.HashData(bytes)));
    }

    public static void Pack(string sourceDirectory, string outputPath)
    {
        CheckExtension(outputPath);
        var source = new DirectoryInfo(sourceDirectory);
        if (source.Attributes.HasFlag(FileAttributes.ReparsePoint))
            throw new InvalidDataException("Expected a regular source directory.");
        byte[]? json = null, module = null;
        foreach (var item in source.EnumerateFileSystemInfos())
        {
            if ((item.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                throw new InvalidDataException("Directories and links are prohibited in the package.");
            switch (item.Name)
            {
                case JsonFile: json = ReadBounded(item.FullName, MaxManifest); break;
                case ModuleFile: module = ReadBounded(item.FullName, MaxModule); break;
                default: throw new InvalidDataException("Unexpected file in the package directory.");
            }
        }
        if (json == null) throw new InvalidDataException("Missing manifest.json.");
        ManifestReader.Parse(json, module != null);
        string destination = Path.GetFullPath(outputPath);
        string folder = Path.GetDirectoryName(destination)!;
        Directory.CreateDirectory(folder);
        string temporary = Path.Combine(folder, Path.GetRandomFileName());
        var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (file)
            using (var archive = new ZipArchive(file, ZipArchiveMode.Create, true))
            {
                Add(archive, JsonFile, json);
                if (module != null) Add(archive, ModuleFile, module);
            }
            File.Move(temporary, destination, true);
        }
        catch { File.Delete(temporary); throw; }
    }

    private static void Add(ZipArchive archive, string name, byte[] data)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        entry.LastWriteTime = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
        using var stream = entry.Open();
        stream.Write(data);
    }

    private static void CheckExtension(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".wwl", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Expected a .wwl file.");
    }

    private static byte[] ReadBounded(string path, int limit)
    {
        using var file = File.OpenRead(path);
        long length = file.Length;
        if (length < 1 || length > limit) throw new InvalidDataException($"File size must be 1..{limit} bytes.");
        var result = new byte[(int)length];
        file.ReadExactly(result);
        return result;
    }
}
