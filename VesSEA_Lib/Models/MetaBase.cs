namespace VesSEA_Lib.Models
{
    
    public class MetaBase
    {
        public string? OriginalPath { get; set; } = null;                   //  original path in DDS
        public string VesSeaPath { get; set; } = string.Empty;              //  hided path in ADS
    }
}
