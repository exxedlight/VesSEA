using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace VesSEA_Lib.Models
{
    public class FileMeta : FileMetaDto
    {
        public FileMeta(string _origPath, string _targetPath, string _prefix = "")
        {
            OriginalPath = _origPath;

            string modifiedName = Path.GetFileNameWithoutExtension(_origPath) + _prefix + Path.GetExtension(_origPath);

            VesSeaPath = Path.Combine(_targetPath, modifiedName);
            MakePreview();
        }
        public FileMeta() : base() { }


        public void FromDto(FileMetaDto _dto)
        {
            OriginalPath = _dto.OriginalPath;
            VesSeaPath = _dto.VesSeaPath;
            Preview = _dto.Preview;
        }

        private void MakePreview()
        {
            if (!File.Exists(OriginalPath)) return;

            try
            {
                using var image = Image.Load(OriginalPath);
                image.Mutate(x => x.Resize(128, 128));

                using var ms = new MemoryStream();
                image.SaveAsPng(ms);

                Preview = Convert.ToBase64String(ms.ToArray());
            }
            catch 
            {
                Preview = null;
            }
        }

        public string GetPreviewImage() => 
            Preview != null ? 
            $"data:image/png;base64,{Preview}" :
            "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==";
    }
}
