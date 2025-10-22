namespace VesSEA_Client.FormManager.Models
{
    public class ResizeCalculationInputData
    {
        public Point currentCursorLocation { get; set; }
        public Point prevCursorLocation { get; set; }
        public Point CurrentFormLocation { get; set; }
        public Size CurrentFormSize { get; set; }
        public ResizeArea resizeArea { get; set; }
    }
}
