namespace VesSEA_Lib.Models
{
    public class AdsRepositoryDto
    {
        public List<FileMeta> Files { get; set; } = new List<FileMeta>();
        public List<DirMeta> Dirs { get; set; } = new List<DirMeta>();
    }
}
