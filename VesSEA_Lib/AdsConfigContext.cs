using VesSEA_Lib.Interfaces;
using VesSEA_Lib.Models;

namespace VesSEA_Lib
{
    public class AdsConfigContext : IConfigWatcher
    {

        public List<FileMeta> Files { get; private set; } = new List<FileMeta>();



        public void AddFile(string _origPath, string _targetPath, string _prefix)
        {
            FileMeta newFile = new FileMeta(
                _origPath: _origPath,
                _targetPath: _targetPath,
                _prefix: _prefix
                );
            Files.Add( newFile );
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
