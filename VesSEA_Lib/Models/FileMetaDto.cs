namespace VesSEA_Lib.Models
{
    public enum FileType
    {
        Image,
        Video,
        Audio,
        Document,
        Unknown
    }

    public class FileMetaDto
    {
        public string? OriginalPath { get; set; } = null;                   //  original path in DDS
        public string VesSeaPath { get; set; } = string.Empty;              //  hided path in ADS
        public FileType Type { get; set; } = FileType.Unknown;              //  enum Type -> (Image, Video, Doc, Audio, Else)
        public string OriginalExtention { get; set; } = string.Empty;       //  original file extention
        public string? PreviewPath { get; set; } = null;                    //  path to VesSEA preview image/icon



        public FileMetaDto() 
        {
            OriginalPath = null;
            VesSeaPath = string.Empty;
            PreviewPath = null;
            Type = FileType.Unknown;
            OriginalExtention = string.Empty;
        }




        public static FileType DetermineType(string extention)
        {
            return extention switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".tiff" or ".webp" => FileType.Image,
                ".mp4" or ".avi" or ".mkv" or ".mov" => FileType.Video,
                ".mp3" or ".ogg" or ".flac" => FileType.Audio,
                ".txt" or ".pdf" or ".doc" or ".docx" or ".pptx" => FileType.Document,
                _ => FileType.Unknown
            };
        }
    }
}
