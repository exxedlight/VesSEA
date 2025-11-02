using System.Text;

namespace VesSEA_Lib.Models
{
    /// <summary>
    /// It means UN-ENCRUPTED data of vault item
    /// </summary>
    public class VaultItem
    {
        public long? contentOffset { get; set; } = null;
        
        public byte[]? _name { get; set; } = null;
        public string? Name => Encoding.UTF8.GetString(_name ?? new byte[0]);

        
        public byte[]? _preview { get; set; } = null;
        public byte[]? _content { get; set; } = null;


        public void SaveContentTo(string dirPath)
        {
            if(_content == null ||  _content.Length == 0) return;

            string fullPath = Path.Combine(dirPath, Name ?? Guid.NewGuid().ToString());
            File.WriteAllBytes(fullPath, _content);
        }

        public string? SavePreviewTo(string dirPath)
        {
            if(_preview == null ||  _preview.Length == 0) return null;

            string fullPath = Path.Combine(dirPath, Name ?? Guid.NewGuid().ToString());
            File.WriteAllBytes(fullPath, _preview);

            return Path.GetFileName(fullPath);
        }

        public void DisposeContent()
        {
            _content = new byte[0];
        }
    }
}
