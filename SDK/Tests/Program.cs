using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using WinWidgetLab.Sdk;

const string json = """{"id":"my-1","name":"Hello","description":"Привет","author":"Jo","kind":"note","accent":"#12abFF","version":"1.0.0","minEngine":"0.2.0"}""";
const string file = "manifest.json", dll = "GlassDeskModule.dll";
string glass = json.Replace("my-1", "glassdesk").Replace("note", "glassdesk");
byte[] opaque = [0, 3, 4, 9];
string root = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, Guid.NewGuid().ToString("N"))).FullName;
string path = Path.Combine(root, "test.wwl");
int passed = 0, failed = 0;
try
{
    Test("Pack and Read preserve fields, default text and hash", () =>
    {
        string src = Directory.CreateDirectory(Path.Combine(root, "src")).FullName;
        File.WriteAllText(Path.Combine(src, file), json);
        Wwl.Pack(src, path);
        var p = Wwl.Read(path);
        Check(p.Manifest == new Manifest("my-1", "Hello", "Привет", "Jo", "note", "#12abFF", "1.0.0", "0.2.0"));
        Check(p.Module == null && p.Sha256 == Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))));
        using (var zip = ZipFile.OpenRead(path)) Check(zip.Entries.Single().FullName == file);
        File.WriteAllText(Path.Combine(src, file), glass);
        File.WriteAllBytes(Path.Combine(src, dll), opaque);
        Wwl.Pack(src, path);
        Check(Wwl.Read(path).Module!.SequenceEqual(opaque));
        File.WriteAllText(Path.Combine(src, "extra"), "data");
        Reject(() => Wwl.Pack(src, path));
        Check(Wwl.Read(path).Module!.SequenceEqual(opaque));
        File.Delete(Path.Combine(src, "extra"));
        File.WriteAllText(Path.Combine(src, file), json);
        Reject(() => Wwl.Pack(src, path));
        File.Delete(Path.Combine(src, dll));
        File.WriteAllText(Path.Combine(src, file), "{}");
        Reject(() => Wwl.Pack(src, path));
    });
    foreach (var kind in new[] {"clock", "monitor", "calendar", "note"})
        Test("deflate " + kind, () =>
        {
            string data = json.Replace("note", kind)[..^1] + ",\"text\":\"a\\nb\"}";
            var p = Read(Zip((file, Utf8(data))));
            Check(p.Manifest.Kind == kind && p.Manifest.Text == "a\nb");
        });
    Test("glassdesk returns opaque module", () => Check(Read(Zip((dll, opaque), (file, Utf8(glass)))).Module!.SequenceEqual(opaque)));

    foreach (string id in new[] {"ab", "My-id", "аbc", "-abc", "abc-", "a--b", "a_b", "a/b", new string('a', 41)})
        BadJson("id " + id, json.Replace("my-1", id));
    foreach (var (key, invalid) in new (string, string)[] {
        ("note", "html"), ("note", "glassdesk"), ("my-1", "glassdesk"), ("Hello", "  "), ("Jo", "\\u0000"),
        ("Hello", "<script>"), ("Hello", "\\uD800"), ("#12abFF", "#GG0000"), ("#12abFF", "123456"),
        ("1.0.0", "1.00.0"), ("1.0.0", "1.0.0-beta"), ("0.2.0", "1.0"), ("0.2.0", "1.2.3.4"), ("minEngine", "MinEngine") })
        BadJson(key + " => " + invalid, json.Replace(key, invalid));
    foreach (string extra in new[] {"\"path\":\"a\"", "\"\\u0069d\":\"xyz\"", "\"text\":null", "\"text\":[]", "\"text\":42"})
        BadJson(extra, json[..^1] + "," + extra + "}");
    BadJson("missing name", json.Replace("\"name\":\"Hello\",", ""));
    BadJson("broken", json[..^1]);
    BadJson("too much text", json[..^1] + ",\"text\":\"" + new string('x', 4097) + "\"}");
    BadJson("oversize compressed manifest", json.PadRight(65537));
    BadJson("missing module", glass);
    BadZip("module for note", Zip((file, Utf8(json)), (dll, opaque)));
    BadZip("wrong glass id", Zip((file, Utf8(json.Replace("note", "glassdesk"))), (dll, opaque)));
    BadZip("empty module", Zip((file, Utf8(glass)), (dll, [])));
    BadZip("oversize compressed module", Zip((file, Utf8(glass)), (dll, new byte[8 * 1024 * 1024 + 1])));
    BadZip("missing manifest", Zip((dll, opaque)));
    foreach (string name in new[] {file, "Manifest.json", "../a", "a/", "x\\y", "other.dll"})
        BadZip("unexpected " + name, Zip((file, Utf8(json)), (name, Utf8(json))));
    BadZip("three entries", Zip((file, Utf8(glass)), (dll, opaque), (dll, opaque)));
    BadZip("empty archive", []);
    BadZip("garbage", new byte[50]);
    var stored = MakeZip(CompressionLevel.NoCompression, (file, Utf8(json)));
    Test("stored ZIP", () => Check(Read(stored).Manifest.Id == "my-1"));
    BadZip("truncated", stored[..^1]);
    BadZip("trailing bytes", [.. stored, 1]);
    BadZip("archive over 9 MiB", new byte[9 * 1024 * 1024 + 1]);
    BadZip("invalid UTF-8", Zip((file, [.. Utf8(json[..^1]), .. Utf8(",\"text\":\""), 0xff, 34, 125])));
    var compressed = Zip((file, Utf8(json)));
    int directoryStart = BitConverter.ToInt32(compressed, compressed.Length - 6);
    foreach (int delta in new[] { -1, 1 })
    {
        var wrongSize = compressed.ToArray();
        BitConverter.GetBytes(Utf8(json).Length + delta).CopyTo(wrongSize, 22);
        BitConverter.GetBytes(Utf8(json).Length + delta).CopyTo(wrongSize, directoryStart + 24);
        BadZip("false inflated length " + delta, wrongSize);
    }
    // A non-final stored DEFLATE block produces all the expected bytes but lacks an end marker.
    int payload = 30 + file.Length;
    ushort len = (ushort)Utf8(json).Length;
    byte[] unfinished = [.. stored[..payload], 0, .. BitConverter.GetBytes(len), .. BitConverter.GetBytes((ushort)~len), .. stored[payload..]];
    int cd = payload + len + 5;
    unfinished[8] = unfinished[cd + 10] = 8;
    BitConverter.GetBytes(len + 5).CopyTo(unfinished, 18);
    BitConverter.GetBytes(len + 5).CopyTo(unfinished, cd + 20);
    BitConverter.GetBytes(cd).CopyTo(unfinished, unfinished.Length - 6);
    BadZip("missing final DEFLATE block", unfinished);
    byte[] padded = [.. compressed[..directoryStart], 0, .. compressed[directoryStart..]];
    int packed = BitConverter.ToInt32(compressed, 18);
    BitConverter.GetBytes(packed + 1).CopyTo(padded, 18);
    BitConverter.GetBytes(packed + 1).CopyTo(padded, directoryStart + 21);
    BitConverter.GetBytes(directoryStart + 1).CopyTo(padded, padded.Length - 6);
    BadZip("trailing data inside DEFLATE", padded);
    int central = BitConverter.ToInt32(stored, stored.Length - 6);
    foreach (var (what, offset) in new[] {("local name", 30), ("local size", 22), ("central CRC", central+16),
        ("payload CRC", 30 + file.Length + json.IndexOf("Hello", StringComparison.Ordinal)), ("encrypted", 6), ("directory", central+38)})
    {
        var damaged = stored.ToArray();
        damaged[offset] ^= (byte)(what == "directory" ? 16 : 1);
        BadZip(what, damaged);
    }
    Test("invalid read leaves no extracted files", () => Check(!File.Exists(Path.Combine(root, file)) && !File.Exists(Path.Combine(root, dll))));
    Test("CLI init, pack, verify and local draft", () =>
    {
        string source = Path.Combine(root, "demo note");
        Cli(0, "init", source);
        Cli(1, "init", source);
        Cli(0, "pack", source, path);
        string hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        Check(Cli(0, "verify", path).Contains(hash));
        Check(Cli(0, "submit", path).Contains("https://github.com/Therealwh/WinWidgetLab/issues/new?template=widget.yml"));
        Check(File.ReadAllText(path + ".draft.txt").Contains(hash));
        Cli(1, "submit", path);
    });
    Test("CLI rejects corrupt package and unknown command", () =>
    {
        var damaged = Path.Combine(root, "bad.wwl");
        File.WriteAllText(damaged, "bad");
        Cli(1, "verify", damaged);
        Cli(1, "submit", damaged);
        Check(!File.Exists(damaged + ".draft.txt"));
        Cli(2, "publish", damaged);
    });
}
finally { Directory.Delete(root, true); }
Console.WriteLine($"Passed {passed}, failed {failed}");
return failed == 0 ? 0 : 1;

string Cli(int expected, params string[] arguments)
{
    var info = new System.Diagnostics.ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "Cli.exe"))
    {
        WorkingDirectory = root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false
    };
    foreach (string argument in arguments) info.ArgumentList.Add(argument);
    using var process = System.Diagnostics.Process.Start(info)!;
    string output = process.StandardOutput.ReadToEnd();
    string errors = process.StandardError.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != expected) throw new Exception($"{arguments[0]}: expected {expected}, got {process.ExitCode} {errors}");
    return output;
}

void Test(string name, Action run)
{
    try { run(); passed++; }
    catch (Exception ex) { failed++; Console.Error.WriteLine($"FAIL {name}: {ex.GetType().Name} {ex.Message}"); }
}
void BadJson(string name, string data) => BadZip(name, Zip((file, Utf8(data))));
void BadZip(string name, byte[] bytes) => Test(name, () => Reject(() => Read(bytes)));
Package Read(byte[] bytes) { File.WriteAllBytes(path, bytes); return Wwl.Read(path); }
static void Reject(Action run)
{
    try { run(); } catch (InvalidDataException) { return; }
    throw new Exception("Invalid input accepted");
}
static void Check(bool ok) { if (!ok) throw new Exception("Assertion failed"); }
static byte[] Utf8(string data) => Encoding.UTF8.GetBytes(data);
static byte[] Zip(params (string, byte[])[] entries) => MakeZip(CompressionLevel.Optimal, entries);
static byte[] MakeZip(CompressionLevel level, params (string, byte[])[] entries)
{
    using var bytes = new MemoryStream();
    using (var archive = new ZipArchive(bytes, ZipArchiveMode.Create, true))
        foreach (var (name, data) in entries)
        {
            using var stream = archive.CreateEntry(name, level).Open();
            stream.Write(data);
        }
    return bytes.ToArray();
}
