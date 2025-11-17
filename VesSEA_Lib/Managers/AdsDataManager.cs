using System.Text.Json;
using VesSEA_Lib.Models;
using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Managers
{
    public class AdsDataManager
    {
        public string MembersPath { get; } = string.Empty;
        protected AdsRepository AdsRepo = new AdsRepository();


        public AdsDataManager(string _configPath)
        {
            MembersPath = _configPath;
            LoadMembersFile();
        }



        #region SAVE / LOAD
        public void SaveMembersFile()
        {
            string configData = JsonSerializer.Serialize(AdsRepo.ToDto(), new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(MembersPath, configData);
        }

        public void LoadMembersFile()
        {
            if (!File.Exists(MembersPath))
            {
                return;
            }
            try
            {
                string configData = File.ReadAllText(MembersPath);
                AdsRepositoryDto? repoDto = JsonSerializer.Deserialize<AdsRepositoryDto>(configData);

                if (repoDto != null)
                    AdsRepo = AdsRepository.FromDto(repoDto);
            }
            catch
            {
                File.WriteAllText(MembersPath, "{}");
            }
        }
        #endregion




        public List<FileMeta> GetAllFiles() => AdsRepo.Files;
        public List<DirMeta> GetAllDirs() => AdsRepo.Dirs;




        #region HIDE / EXTRACT
        /// <summary>
        /// Hide file to ADS with adding to AdsRepo
        /// </summary>
        /// <returns>Log string</returns>
        public string? HideFile(string originalPath, string vesSeaPath, string prefix = "", Action<string>? log = null)
        {

            string adsPath = $"{vesSeaPath}:" +
                $"{(string.IsNullOrWhiteSpace(prefix) ? "" : $"{prefix}_")}" +
                $"{Path.GetFileNameWithoutExtension(originalPath)}";


            // 1. Прячем файл в ADS
            AdsWorker.HideFile(originalPath, adsPath);

            // 2. Создаём FileMeta и добавляем в репозиторий
            var meta = new FileMeta(originalPath, adsPath);
            AdsRepo.AddFile(meta);

            SaveMembersFile();

            string result = $"[OK] Copy: {originalPath} ==> {vesSeaPath}";
            log?.Invoke(result);
            return result;
        }

        /// <summary>
        /// Extracts ADS from AdsRepo WITH removing from Repo
        /// </summary>
        /// <returns>Log string</returns>
        public string? ExtractFile(string vesSeaPath, string targetPath, Action<string>? log = null)
        {
            //  1. Find record in files
            var meta = AdsRepo.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);

            //  2. No file, try find in dirs
            if (meta == null)
            {
                foreach (var dir in AdsRepo.Dirs)
                {
                    meta = dir.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
                    if (meta != null) break;
                }
            }
            
            if(meta == null)                 
                throw new ArgumentException("No file in config", nameof(vesSeaPath));

            // 2. Extract + delete ADS
            AdsWorker.ExtractFile(vesSeaPath, targetPath);
            AdsWorker.Remove(vesSeaPath);

            // 3. Remove from repo
            AdsRepo.RemoveFile(vesSeaPath);
            SaveMembersFile();

            string result = $"[OK] Extract: {vesSeaPath} ==> {targetPath}";
            log?.Invoke(result);
            return result;
        }

        /// <summary>
        /// Raw ADS extraction (from adsPath to targerPath), without AdsRepo sync
        /// </summary>
        /// <param name="adsPath">Path to ADS</param>
        /// <param name="targerPath">Path to extract (with filename)</param>
        /// <returns>true if all done, false if error</returns>
        public bool RawExtract(string adsPath, string targerPath)
        {
            try
            {
                AdsWorker.ExtractFile(adsPath, targerPath);
                return true;
            }
            catch { return false; }
        }



        public string? HideDir(string originalPath, string targetPath, string prefix = "", Action<string>? log = null)
        {
            List<string> files = Directory.GetFiles(originalPath).ToList();
            log?.Invoke($"[HIDE DIR] Found {files.Count} files in '{originalPath}'");

            var dirMeta = new DirMeta
            {
                OriginalPath = originalPath,
                VesSeaPath = targetPath
            };

            int i = 1;
            foreach (var file in files)
            {
                string fileNameNoExt = Path.GetFileNameWithoutExtension(file);
                string adsStreamName = string.IsNullOrWhiteSpace(prefix)
                    ? fileNameNoExt
                    : $"{prefix}_{fileNameNoExt}";
                string adsPath = $"{targetPath}:{adsStreamName}";

                log?.Invoke($"[HIDE DIR] [{i}/{files.Count}] Hiding '{file}' → '{adsPath}'");
                AdsWorker.HideFile(file, adsPath);

                var fileMeta = new FileMeta(file, adsPath);
                dirMeta.Files.Add(fileMeta);
                i++;
            }

            AdsRepo.AddDir(dirMeta);

            SaveMembersFile();
            string result = $"[FINISHED] Directory '{originalPath}' hiding complete! ({files.Count} files)";
            log?.Invoke(result);
            return result;
        }
        public string? ExtractDir(string vesSeaPath, string targetPath, Action<string>? log = null)
        {
            var meta = AdsRepo.Dirs.FirstOrDefault(d => d.VesSeaPath == vesSeaPath);
            if (meta == null) throw new ArgumentException("No dir in config", nameof(vesSeaPath));

            log?.Invoke($"[EXTRACT DIR] Extracting files from {vesSeaPath} ({meta.Files.Count} files)");

            int i = 1;
            foreach(var file in meta.Files)
            {
                AdsWorker.ExtractFile(
                    file.VesSeaPath,
                    $"{targetPath}{Path.DirectorySeparatorChar}{Path.GetFileName(file.OriginalPath)}"
                );
                AdsWorker.Remove(file.VesSeaPath);

                log?.Invoke($"[EXTRACT DIR] [{i}/{meta.Files.Count}] Extracted '{file.VesSeaPath}' → '{targetPath}{Path.DirectorySeparatorChar}{Path.GetFileName(file.OriginalPath)}'");
                i++;
            }

            AdsRepo.RemoveDir(meta.VesSeaPath);
            SaveMembersFile();

            string result = $"[FINISHED] Dir '{vesSeaPath}' extraction complete! ({meta.Files.Count} files)";
            log?.Invoke(result);
            return result;
        }
        #endregion

        #region OPEN / SHOW ONLY

        /// <summary>
        /// Simple copy ADS data to targetPath, without removing from AdsRepo
        /// Used for TEMP show without full extraction
        /// </summary>
        /// <param name="vesSeaPath">Path to ADS</param>
        /// <param name="targetPath">Path to target (with filename)</param>
        /// <param name="log">Log UI element</param>
        /// <returns>Log string</returns>
        public string? CopyToTemp(string vesSeaPath, string targetPath, Action<string>? log = null)
        {
            //  1. Find record in files
            var meta = AdsRepo.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
            
            //  2. No file, try find in dirs
            if (meta == null)
            {
                foreach (var dir in AdsRepo.Dirs)
                {
                    meta = dir.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
                    if (meta != null) break;
                }
            }

            if (meta == null)
                throw new ArgumentException("No file in config", nameof(vesSeaPath));

            // 3. Extract
            AdsWorker.ExtractFile(vesSeaPath, targetPath);

            string result = $"[OK] Extract: {vesSeaPath} ==> {targetPath}";
            log?.Invoke(result);
            return result;
        }

        #endregion
    }
}
