using PakEditor.Model;

namespace PakEditor
{
    public class PakArchiveEditor
    {
        public void ListPak(string archive)
        {
            using (var file = File.OpenRead(archive))
            using (var reader = new PakFileReader(file))
            {
                var pakFile = reader.ReadPakFile();

                foreach (var entry in pakFile.Files)
                {
                    Console.WriteLine($"{entry.Offset,12} {entry.Size,10}  {entry.FileName}");
                }

                Console.WriteLine($"{pakFile.Files.Count} entries in {archive}");
            }
        }

        public void ExtractPak(string archive, string outputFolder, string? filter = null)
        {
            using (var file = File.OpenRead(archive))
            using (var reader = new PakFileReader(file))
            {
                var pakFile = reader.ReadPakFile();
                var extracted = 0;

                foreach (var entry in pakFile.Files)
                {
                    if (filter != null && !entry.FileName.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var outPath = Path.Combine(outputFolder, entry.FileName.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);

                    File.WriteAllBytes(outPath, reader.ReadEntry(entry));
                    extracted++;
                }

                Console.WriteLine($"Extracted {extracted} entries to {outputFolder}");
            }
        }

        public void BuildPak(string inputFolder, string archive, string[]? excludedExtensions = null)
        {
            inputFolder = Path.GetFullPath(inputFolder).TrimEnd(Path.DirectorySeparatorChar);
            excludedExtensions ??= Array.Empty<string>();

            var files = Directory.GetFiles(inputFolder, "*", SearchOption.AllDirectories)
                .Where(f => !excludedExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .OrderBy(f => f, StringComparer.Ordinal);

            var pakFile = new PakFile();
            pakFile.Magic = "PACK";

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(archive))!);

            using (var outFile = File.Create(archive))
            using (var writer = new PakFileWriter(outFile))
            {
                writer.Write(pakFile);

                foreach (var file in files)
                {
                    var data = File.ReadAllBytes(file);
                    var entry = new PakEntry();

                    entry.FileName = Path.GetRelativePath(inputFolder, file).Replace('\\', '/');
                    entry.Size = data.Length;
                    entry.Offset = (int)writer.BaseStream.Position;

                    writer.Write(data);
                    pakFile.Files.Add(entry);

                    Console.WriteLine($"{entry.Size,10}  {entry.FileName}");
                }

                pakFile.FileTableOffset = (int)writer.BaseStream.Position;
                pakFile.FileTableSize = pakFile.Files.Count * 64;

                foreach (var entry in pakFile.Files)
                {
                    writer.Write(entry);
                }

                writer.Write(pakFile);
            }

            Console.WriteLine($"Wrote {pakFile.Files.Count} entries to {archive}");
        }
    }
}
