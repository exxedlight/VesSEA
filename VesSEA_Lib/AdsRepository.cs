using VesSEA_Lib.Interfaces;
using VesSEA_Lib.Models;

namespace VesSEA_Lib
{
    public class AdsRepository : IRepo
    {

        public List<FileMeta> Files { get; private set; } = new List<FileMeta>();


        public void SetAll(List<FileMeta> files)
        {
            Files.Clear();
            Files.AddRange(files);
        }

        public void AddFile(string _origPath, string _targetPath, string _prefix)
        {
            FileMeta newFile = new FileMeta(
                _origPath: _origPath,
                _targetPath: _targetPath,
                _prefix: _prefix
                );
            Files.Add( newFile );
        }
        public void AddFile(FileMeta file)
        {
            Files.Add(file);
        }


        public void RemoveFile(string _targetPath)
        {
            FileMeta? rFile = Files.FirstOrDefault(x => x.VesSeaPath == _targetPath);

            if (rFile != null)
            {
                Files.Remove(rFile);
            }
        }
    }
}
