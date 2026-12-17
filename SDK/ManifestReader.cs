using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WinWidgetLab.Sdk;

internal static class ManifestReader
{
    private const string VersionPattern = @"\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z";

    internal static Manifest Parse(byte[] bytes, bool hasModule)
    {
        try
        {
            int bom = bytes.AsSpan().StartsWith(Encoding.UTF8.Preamble) ? 3 : 0;
            using var doc = JsonDocument.Parse(bytes.AsMemory(bom), new JsonDocumentOptions { MaxDepth = 2 });
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Expected a JSON object in manifest.json.");
            foreach (var field in doc.RootElement.EnumerateObject())
            {
                if (field.Name is not ("id" or "name" or "description" or "author" or "kind" or "accent" or "version" or "minEngine" or "text") ||
                    field.Value.ValueKind != JsonValueKind.String || !fields.TryAdd(field.Name, field.Value.GetString()!))
                    throw new InvalidDataException("Unknown, duplicate or non-string field in manifest.json.");
            }

            string Get(string key, int maxLength, string? pattern = null)
            {
                if (!fields.TryGetValue(key, out var value) && key == "text") return "";
                if (value is null || value.Length > maxLength || (key != "text" && string.IsNullOrWhiteSpace(value)) ||
                    !PlainText(value, key == "text") || (pattern != null && !Regex.IsMatch(value, pattern)))
                    throw new InvalidDataException($"Missing or invalid manifest field '{key}'.");
                return value;
            }
            var m = new Manifest(Get("id", 40, @"\A[a-z0-9]+(-[a-z0-9]+)*\z"), Get("name", 100),
                Get("description", 1024), Get("author", 100), Get("kind", 16), Get("accent", 7, @"\A#[0-9a-fA-F]{6}\z"),
                Get("version", 32, VersionPattern), Get("minEngine", 32, VersionPattern), Get("text", 4096));
            if (m.Id.Length < 3) throw new InvalidDataException("Widget id must contain at least 3 characters.");
            if (!Version.TryParse(m.Version, out _) || !Version.TryParse(m.MinEngine, out _))
                throw new InvalidDataException("Version components must fit Int32.");
            if (m.Kind is not ("clock" or "monitor" or "calendar" or "note" or "glassdesk"))
                throw new InvalidDataException("Unsupported widget kind.");
            if ((m.Kind == "glassdesk") != hasModule || (m.Id == "glassdesk") != hasModule)
                throw new InvalidDataException("GlassDeskModule.dll requires both kind and id glassdesk, and vice versa.");
            return m;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw new InvalidDataException("Malformed UTF-8 JSON in manifest.json.", ex);
        }
    }

    private static bool PlainText(string value, bool multiline)
    {
        foreach (var rune in value.EnumerateRunes())
        {
            if (multiline && rune.Value is '\n' or '\r' or '\t') continue;
            if (rune.Value is '<' or '>' || Rune.GetUnicodeCategory(rune) is UnicodeCategory.Control or
                UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator) return false;
        }
        return true;
    }
}
