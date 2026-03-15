using PakEditor.Model;
using System.Text;

namespace PakEditor
{
    public class PakFileReader : BinaryReader
    {
        public PakFileReader(Stream input) : base(input)
        { }

        public PakFile ReadPakFile()
        {
            var pakFile = new PakFile();

            pakFile.Magic = Encoding.ASCII.GetString(ReadBytes(4));
            if (pakFile.Magic != "PACK")
            {
                throw new InvalidDataException($"Invalid magic {pakFile.Magic}");
            }

            pakFile.FileTableOffset = ReadInt32();
            pakFile.FileTableSize = ReadInt32();

            BaseStream.Seek(pakFile.FileTableOffset, SeekOrigin.Begin);

            var numberOfFiles = pakFile.FileTableSize / 64;
            for (var i = 0; i < numberOfFiles; i++)
            {
                var entry = new PakEntry();

                entry.FileName = Encoding.ASCII.GetString(ReadBytes(56)).TrimEnd('\0');
                entry.Offset = ReadInt32();
                entry.Size = ReadInt32();

                pakFile.Files.Add(entry);
            }

            return pakFile;
        }

        public byte[] ReadEntry(PakEntry entry)
        {
            BaseStream.Seek(entry.Offset, SeekOrigin.Begin);
            return ReadBytes(entry.Size);
        }
    }

}
