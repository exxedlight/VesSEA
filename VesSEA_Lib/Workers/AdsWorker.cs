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
            // Удаление ADS: открываем с Truncate
            using var fs = new FileStream(adsPath, FileMode.Truncate, FileAccess.Write);
            // После закрытия потока ADS исчезает
        }

        public static void HideDir(string from, string to, bool dropOriginal = false)
        {
            Directory.CreateDirectory(to);
            foreach (var file in Directory.GetFiles(from))
            {
                var name = Path.GetFileName(file);
                HideFile(file, Path.Combine(to, name), dropOriginal);
            }
        }

        public static void ExtractDir(string from, string to, bool dropADS = false)
        {
            Directory.CreateDirectory(to);
            foreach (var file in Directory.GetFiles(from))
            {
                var name = Path.GetFileName(file);
                ExtractFile(file, Path.Combine(to, name), dropADS);
            }
        }
    }
}
