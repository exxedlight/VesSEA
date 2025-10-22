namespace VesSEA_Client.RazorData
{
    public enum ContentArea
    {
        None,
        ADS,
        Encryption
    }

    public class LayoutStates
    {
        public event Action? OnChange;

        
        public ContentArea contentArea { get; set; } = ContentArea.ADS;



        public void NotifyStateChanged() => OnChange?.Invoke();
    }
}
