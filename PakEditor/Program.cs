using PakEditor;

if (args.Length < 2)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  PakEditor list    <archive.pak>");
    Console.WriteLine("  PakEditor extract <archive.pak> <output folder> [name filter]");
    Console.WriteLine("  PakEditor build   <input folder> <archive.pak> [excluded extensions, e.g. .psd,.txt]");
    return 1;
}

var editor = new PakArchiveEditor();

switch (args[0].ToLowerInvariant())
{
    case "list":
        editor.ListPak(args[1]);
        break;

    case "extract":
        if (args.Length < 3) goto default;
        editor.ExtractPak(args[1], args[2], args.Length > 3 ? args[3] : null);
        break;

    case "build":
        if (args.Length < 3) goto default;
        editor.BuildPak(args[1], args[2], args.Length > 3 ? args[3].Split(',') : null);
        break;

    default:
        Console.Error.WriteLine($"Unknown command: {string.Join(' ', args)}");
        return 1;
}

return 0;
