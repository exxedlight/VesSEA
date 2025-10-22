using System.Text.Json;
using VesSEA_Lib.Models;

namespace VesSEA_Lib.Managers
{
    public class AdsManagerBase
    {
        public string ConfPath { get; private set; }
        protected AdsRepository _context;


        public AdsManagerBase(string _path)
        {
            ConfPath = _path;
            _context = new AdsRepository();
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
            var dtos = _context.Files.Select(f => new FileMetaDto
            {
                OriginalPath = f.OriginalPath,
                VesSeaPath = f.VesSeaPath,
                Preview = f.Preview
            }).ToList();

            string json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfPath, json);
        }

        public List<FileMeta> GetAll() => _context.Files;
    }
}
