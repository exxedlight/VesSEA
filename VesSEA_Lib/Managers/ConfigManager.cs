using System.Text.Json;
using VesSEA_Lib.Models;

namespace VesSEA_Lib.Managers
{
    public class ConfigManager
    {
        public string ConfPath { get; private set; }
        private AdsConfigContext _context;

        public List<FileMeta> Files => _context.Files;


        public ConfigManager(string _path)
        {
            ConfPath = _path;
            _context = new AdsConfigContext();
            LoadData();
        }

        private void LoadData()
        {
            string textData = File.ReadAllText(ConfPath);
            List<FileMetaDto>? _dtos = JsonSerializer.Deserialize<List<FileMetaDto>>(textData);
            
            if(_dtos == null || _dtos.Count == 0)
                return;
            

            foreach(var dto in _dtos)
            {
                FileMeta _meta = new FileMeta();
                _meta.FromDto(dto);
                _context.Files.Add(_meta);
            }
        }

        public void SaveChanges()
        {
            var dtos = Files.Select(f => new FileMetaDto
            {
                OriginalPath = f.OriginalPath,
                VesSeaPath = f.VesSeaPath,
                Preview = f.Preview
            }).ToList();

            string json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfPath, json);
        }
    }
}
