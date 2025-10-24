using VesSEA_Lib.Models;

namespace VesSEA_Lib
{
    public class AdsRepositoryDto
    {
        public List<FileMeta> Files { get; set; } = new List<FileMeta>();
        public List<DirMeta> Dirs { get; set; } = new List<DirMeta>();
    }
}
