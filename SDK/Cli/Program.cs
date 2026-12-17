using System.Text;
using System.Text.Json;
using WinWidgetLab.Sdk;

Console.OutputEncoding = Encoding.UTF8;
try
{
    switch (args)
    {
        case ["init", var directory]:
            var source = Directory.CreateDirectory(directory);
            if (source.Attributes.HasFlag(FileAttributes.ReparsePoint) || source.EnumerateFileSystemInfos().Any())
                throw new InvalidDataException("Укажите пустой каталог без перенаправления.");
            var sample = new Manifest("my-note", "My note", "A short reminder", "Your name", "note",
                "#247D71", "1.0.0", "1.0.0", "Take a break");
            WriteNew(Path.Combine(source.FullName, "manifest.json"), JsonSerializer.Serialize(sample,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }));
            break;
        case ["pack", var directory, var output]:
            Wwl.Pack(directory, output);
            Show(Wwl.Read(output));
            break;
        case ["verify", var path]:
            Show(Wwl.Read(path));
            break;
        case ["submit", var path]:
            Draft(path, Wwl.Read(path));
            break;
        default:
            Console.WriteLine("""
                Cli init <пустой каталог>
                Cli pack <каталог> <пакет.wwl>
                Cli verify <пакет.wwl>
                Cli submit <пакет.wwl>   Только локальный черновик и ссылка на форму.
                """);
            return args is ["--help"] or ["-h"] ? 0 : 2;
    }
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

static void Show(Package package)
{
    Console.WriteLine($"{package.Manifest.Id} {package.Manifest.Version} ({package.Manifest.Kind})");
    Console.WriteLine($"SHA-256 {package.Sha256}");
    if (package.Module != null) Console.WriteLine("Модуль присутствует. Доверие проверяет хост.");
}

static void WriteNew(string path, string content)
{
    using (var writer = new StreamWriter(new FileStream(path, FileMode.CreateNew, FileAccess.Write)))
        writer.WriteLine(content);
    Console.WriteLine(Path.GetFullPath(path));
}

static void Draft(string path, Package package)
{
    const string form = "https://github.com/Therealwh/WinWidgetLab/issues/new?template=widget.yml";
    var m = package.Manifest;
    WriteNew(path + ".draft.txt", $"""
        [Widget] {m.Name} {m.Version}
        Автор: {m.Author}
        Ссылка на пакет .wwl: [заполните]
        Ссылка на исходники: [заполните]
        SHA-256 пакета: {package.Sha256}
        Лицензия: [заполните]
        Описание: {m.Id} {m.Version} ({m.Kind}), minEngine {m.MinEngine}. {m.Description}

        {form}
        """);
    Console.WriteLine("Черновик сохранён локально. Для передачи на модерацию заполните форму вручную.");
    Console.WriteLine(form);
}
