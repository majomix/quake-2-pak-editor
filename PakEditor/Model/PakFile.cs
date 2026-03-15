namespace PakEditor.Model
{
    public class PakFile
    {
        public string Magic { get; set; }
        public int FileTableOffset { get; set; }
        public int FileTableSize { get; set; }

        public List<PakEntry> Files = new();
    }
}
