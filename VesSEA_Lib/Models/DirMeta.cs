namespace VesSEA_Lib.Models
{
    public class DirMeta
    {
        public string OriginalPath { get; set; } = string.Empty;
        public string VesSeaPath { get; set; } = string.Empty;
        public List<FileMeta> Files { get; set; } = new List<FileMeta>();
    }
}
