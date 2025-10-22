namespace VesSEA_Lib.Models
{
    public class FileMetaDto
    {
        public string? OriginalPath { get; set; } = null;
        public string VesSeaPath { get; set; } = string.Empty;

        public string? Preview { get; set; } = null;

        public FileMetaDto() 
        {
            OriginalPath = null;
            VesSeaPath = string.Empty;
            Preview = null;
        }
    }
}
