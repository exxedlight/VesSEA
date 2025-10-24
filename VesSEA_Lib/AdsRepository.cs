using VesSEA_Lib.Interfaces;
using VesSEA_Lib.Models;

namespace VesSEA_Lib
{
    public class AdsRepository : IRepo
    {

        public List<FileMeta> Files { get; private set; } = new List<FileMeta>();
        public List<DirMeta> Dirs { get; private set; } = new List<DirMeta>();


        public static AdsRepository FromDto(AdsRepositoryDto dto) =>
            new() { Files = dto.Files, Dirs = dto.Dirs };

        public AdsRepositoryDto ToDto() =>
            new() { Files = Files, Dirs = Dirs };






        public void SetAll(List<FileMeta> files, List<DirMeta> dirs)
        {
            Files.Clear();
            Dirs.Clear();
            Files.AddRange(files);
            Dirs.AddRange(dirs);
        }

        public void AddFile(string _origPath, string _targetPath)
        {
            FileMeta newFile = new FileMeta(
                _origPath: _origPath,
                _targetPath: _targetPath
                );
            Files.Add( newFile );
        }

        public void AddFile(FileMeta file) => Files.Add(file);
        public void AddDir(DirMeta dir) => Dirs.Add(dir);
        


        public void RemoveFile(string _targetPath)
        {
            FileMeta? rFile = Files.FirstOrDefault(x => x.VesSeaPath == _targetPath);

            if (rFile != null)
            {
                //AdsWorker.Remove(rFile.VesSeaPath);
                Files.Remove(rFile);
            }
        }

        public void RemoveDir(string _targetPath)
        {
            DirMeta? rDir = Dirs.FirstOrDefault(x => x.VesSeaPath == _targetPath);

            if (rDir == null)
                return;
            
            /*foreach(var file in rDir.Files)
            {
                AdsWorker.Remove(file.VesSeaPath);
            }*/
                
            Dirs.Remove(rDir);
        }
    }
}
