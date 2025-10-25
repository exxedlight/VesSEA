namespace VesSEA_Lib.Models
{
    public class DirMeta : MetaBase
    {
        public List<FileMeta> Files { get; set; } = new List<FileMeta>();
    }
}
