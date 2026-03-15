using System.Text;
using PakEditor.Model;

namespace PakEditor
{
    public class PakFileWriter : BinaryWriter
    {
        public PakFileWriter(Stream input) : base(input)
        { }

        public void Write(PakFile pakFile)
        {
            BaseStream.Seek(0, SeekOrigin.Begin);

            Write(Encoding.ASCII.GetBytes(pakFile.Magic));
            Write(pakFile.FileTableOffset);
            Write(pakFile.FileTableSize);
        }

        public void Write(PakEntry entry)
        {
            var fileNameBytes = Encoding.ASCII.GetBytes(entry.FileName.Replace("\\", "/"));
            var padding = 56 - fileNameBytes.Length;
            var zeros = new byte[padding];
            Write(fileNameBytes);
            Write(zeros);
            Write(entry.Offset);
            Write(entry.Size);
        }
    }
}
