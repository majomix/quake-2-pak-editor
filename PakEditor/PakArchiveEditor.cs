using PakEditor.Model;

namespace PakEditor
{
    public class PakArchiveEditor
    {
        public PakArchiveEditor()
        {
            ImportPak();
        }

        public void ExtractPak()
        {
            using (var file = File.Open(@"G:\SteamLibrary\steamapps\common\Quake 2\rerelease\baseq2\pak0.pak", FileMode.Open))
            using (var reader = new PakFileReader(file))
            {
                var pakFile = reader.ReadPakFile();

                foreach (var entry in pakFile.Files)
                {
                    var outPath = $@"G:\SteamLibrary\steamapps\common\Quake 2\rerelease\baseq2\pak0\{entry.FileName}";
                    Directory.CreateDirectory(Path.GetDirectoryName(outPath));

                    var data = reader.ReadEntry(entry);
                    File.WriteAllBytes(outPath, data);
                }
            }
        }

        public void ImportPak()
        {
            var path = @"D:\Preklady\Quake 2\pak1";
            var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".psd") && (!f.EndsWith(".tga") || f.Contains("n64"))).OrderBy(f => f);

            var pakFile = new PakFile();
            pakFile.Magic = "PACK";

            using (var outFile = File.Create(@"G:\SteamLibrary\steamapps\common\Quake 2\rerelease\baseq2\pak1.pak"))
            using (var writer = new PakFileWriter(outFile))
            {
                writer.Write(pakFile);

                foreach (var file in files)
                {
                    var data = File.ReadAllBytes(file);
                    var entry = new PakEntry();

                    var filePath = file.Split($"{path}\\");

                    entry.FileName = filePath[1];
                    entry.Size = data.Length;
                    entry.Offset = (int)writer.BaseStream.Position;

                    writer.Write(data);
                    pakFile.Files.Add(entry);
                }

                pakFile.FileTableOffset = (int)writer.BaseStream.Position;
                pakFile.FileTableSize = pakFile.Files.Count * 64;

                foreach (var entry in pakFile.Files)
                {
                    writer.Write(entry);
                }

                writer.Write(pakFile);
            }
        }
    }
}
