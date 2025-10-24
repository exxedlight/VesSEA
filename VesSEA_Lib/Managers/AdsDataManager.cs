using System.Text.Json;
using VesSEA_Lib.Models;
using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Managers
{
    public class AdsDataManager
    {
        public string ConfigPath { get; } = string.Empty;
        protected AdsRepository AdsRepo = new AdsRepository();


        public AdsDataManager(string _configPath)
        {
            ConfigPath = _configPath;
            LoadConfig();
        }



        #region SAVE / LOAD
        public void SaveConfig()
        {
            string configData = JsonSerializer.Serialize(AdsRepo.ToDto(), new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, configData);
        }

        public void LoadConfig()
        {
            if (!File.Exists(ConfigPath))
            {
                return;
            }
            try
            {
                string configData = File.ReadAllText(ConfigPath);
                AdsRepositoryDto? repoDto = JsonSerializer.Deserialize<AdsRepositoryDto>(configData);

                if (repoDto != null)
                    AdsRepo = AdsRepository.FromDto(repoDto);
            }
            catch
            {
                File.WriteAllText(ConfigPath, "{}");
            }
        }
        #endregion




        public List<FileMeta> GetAll() => AdsRepo.Files;




        #region HIDE / EXTRACT
        public string? HideFile(string originalPath, string vesSeaPath, string prefix = "")
        {

            string adsPath = $"{vesSeaPath}:" +
                $"{(string.IsNullOrWhiteSpace(prefix) ? "" : $"{prefix}_")}" +
                $"{Path.GetFileNameWithoutExtension(originalPath)}";


            // 1. Прячем файл в ADS
            AdsWorker.HideFile(originalPath, adsPath);

            // 2. Создаём FileMeta и добавляем в репозиторий
            var meta = new FileMeta(originalPath, adsPath);
            AdsRepo.AddFile(meta);

            SaveConfig();

            string result = $"[OK] Copy: {originalPath} ==> {vesSeaPath}";
            return result;
        }
        public string? ExtractFile(string vesSeaPath, string targetPath)
        {
            // 1. Find record
            var meta = AdsRepo.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
            if (meta == null) throw new ArgumentException("No file in config", nameof(vesSeaPath));

            // 2. Extract + delete ADS
            AdsWorker.ExtractFile(vesSeaPath, targetPath);
            AdsWorker.Remove(vesSeaPath);

            // 3. Remove from repo
            AdsRepo.RemoveFile(vesSeaPath);
            SaveConfig();

            string result = $"[OK] Extract: {vesSeaPath} ==> {targetPath}";
            return result;
        }



        public string? HideDir(string originalPath, string targetPath, string prefix = "")
        {
            List<string> files = Directory.GetFiles(originalPath).ToList();

            var dirMeta = new DirMeta
            {
                OriginalPath = originalPath,
                VesSeaPath = targetPath
            };

            foreach (var file in files)
            {
                string fileNameNoExt = Path.GetFileNameWithoutExtension(file);
                string adsStreamName = string.IsNullOrWhiteSpace(prefix)
                    ? fileNameNoExt
                    : $"{prefix}_{fileNameNoExt}";
                string adsPath = $"{targetPath}:{adsStreamName}";

                AdsWorker.HideFile(file, adsPath);

                var fileMeta = new FileMeta(file, adsPath);
                dirMeta.Files.Add(fileMeta);
            }

            AdsRepo.AddDir(dirMeta);

            SaveConfig();
            string result = $"[FINISHED] Directory '{originalPath}' hiding complete! ({files.Count} files)";
            return result;
        }
        public string? ExtractDir(string vesSeaPath, string targetPath)
        {
            var meta = AdsRepo.Dirs.FirstOrDefault(d => d.VesSeaPath == vesSeaPath);
            if (meta == null) throw new ArgumentException("No dir in config", nameof(vesSeaPath));

            foreach(var file in meta.Files)
            {
                AdsWorker.ExtractFile(
                    file.VesSeaPath,
                    $"{targetPath}{Path.DirectorySeparatorChar}{Path.GetFileName(file.OriginalPath)}"
                );
                AdsWorker.Remove(file.VesSeaPath);
            }

            AdsRepo.RemoveDir(meta.VesSeaPath);
            SaveConfig();

            string result = $"[FINISHED] Dir '{vesSeaPath}' extraction complete! ({meta.Files.Count} files)";
            return result;
        }
        #endregion

    }
}
