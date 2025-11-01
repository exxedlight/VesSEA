namespace VesSEA_Lib.Workers
{
    public static class AdsWorker
    {
        public static void HideFile(string from, string to, bool dropOriginal = false)
        {
            using var src = new FileStream(from, FileMode.Open, FileAccess.Read);

            using var dst = new FileStream(to, FileMode.Create, FileAccess.Write);
            src.CopyTo(dst);

            if (dropOriginal) File.Delete(from);
        }

        public static void ExtractFile(string from, string to, bool dropADS = false)
        {
            using var src = new FileStream(from, FileMode.Open, FileAccess.Read);
            using var dst = new FileStream(to, FileMode.Create, FileAccess.Write);
            src.CopyTo(dst);

            if (dropADS) Remove(from);
        }

        public static void Remove(string adsPath)
        {
            // Removing ADS: open with Truncate (Zero-size)
            using var fs = new FileStream(adsPath, FileMode.Truncate, FileAccess.Write);
            // After stream`s closing - ADS dissapears
        }
    }
}
