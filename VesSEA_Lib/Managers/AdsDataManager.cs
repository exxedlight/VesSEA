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
            string configData = JsonSerializer.Serialize(AdsRepo.Files, new JsonSerializerOptions { WriteIndented = true });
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
                List<FileMeta>? files = JsonSerializer.Deserialize<List<FileMeta>>(configData);

                if (files != null)
                    AdsRepo.SetAll(files);
            }
            catch
            {
                File.WriteAllText(ConfigPath, "[]");
            }
        }
        #endregion




        public List<FileMeta> GetAll() => AdsRepo.Files;




        #region HIDE / EXTRACT
        public string? Hide(string originalPath, string vesSeaPath)
        {
            // 1. Прячем файл в ADS
            AdsWorker.HideFile(originalPath, vesSeaPath);

            // 2. Создаём FileMeta и добавляем в репозиторий
            var meta = new FileMeta(originalPath, vesSeaPath, "");
            AdsRepo.AddFile(meta);

            SaveConfig();

            string result = $"[OK] Copy: {originalPath} ==> {vesSeaPath}";
            return result;
        }
        public string? Extract(string vesSeaPath, string targetPath)
        {
            // 1. Находим запись
            var meta = AdsRepo.Files.FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
            if (meta == null) throw new ArgumentException("Файл не найден в конфиге", nameof(vesSeaPath));

            // 2. Извлекаем
            AdsWorker.ExtractFile(vesSeaPath, targetPath);

            // 3. Удаляем из репозитория
            AdsRepo.RemoveFile(vesSeaPath);
            SaveConfig();

            string result = $"[OK] Extract: {vesSeaPath} ==> {targetPath}";
            return result;
        }
        #endregion

    }
}
