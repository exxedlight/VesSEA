using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Models
{
    public class FileMeta : FileMetaDto
    {
        public FileMeta(string _origPath, string _targetPath, string _prefix = "")
        {
            OriginalPath = _origPath;

            string modifiedName = 
                Path.GetFileNameWithoutExtension(_origPath) 
                + _prefix 
                + Path.GetExtension(_origPath);
            
            VesSeaPath = Path.Combine(_targetPath, modifiedName);
            
            MakePreview();
        }
        public FileMeta() : base() { }


        public void FromDto(FileMetaDto _dto)
        {
            OriginalPath = _dto.OriginalPath;
            VesSeaPath = _dto.VesSeaPath;
            PreviewPath = _dto.PreviewPath;
        }

        private void MakePreview()
        {
            PreviewPath = PreviewWorker.MakeFromRealPath(OriginalPath);
        }

        public void RemadePreview()
        {
            PreviewPath = PreviewWorker.MakeFromStream(VesSeaPath);
        }

        public string GetPreviewImage() => 
            PreviewPath != null ? 
            $"data:image/png;base64,{PreviewPath}" :
            "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==";
    }
}
