using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Models
{
    public class FileMeta : FileMetaDto
    {
        public FileMeta(string _origPath, string _targetPath)
        {
            OriginalPath = _origPath;
            VesSeaPath = _targetPath;

            OriginalExtention = Path.GetExtension(OriginalPath).ToLower();
            Type = DetermineType(OriginalExtention);
            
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

        public string? GetPreviewImage() =>
            PreviewPath ?? PreviewWorker._FromBaseType(FileType.Unknown);
    }
}
