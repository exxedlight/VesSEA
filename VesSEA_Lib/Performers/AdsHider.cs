namespace VesSEA_Lib.Performers
{
    public class AdsHider
    {

        public void HideFile(string originalPath, string vesSeaPath, bool dropSource = false)
        {
            if (!File.Exists(originalPath)) throw new FileNotFoundException("Файл не знайдено", originalPath);

            var content = File.ReadAllBytes(originalPath);
            File.WriteAllBytes(vesSeaPath, content);

            if (dropSource)
                File.Delete(originalPath);
        }


        public void ExtractFile(string vesSeaPath, string originalPath, bool dropSource = false)
        {
            if (!File.Exists(vesSeaPath)) throw new FileNotFoundException("ADS-файл не знайдено", vesSeaPath);

            var content = File.ReadAllBytes(vesSeaPath);
            File.WriteAllBytes(originalPath, content);

            if(dropSource)
                File.Delete(vesSeaPath);
        }

        // Для папок — пока заглушка
        public void HideDir(string dirPath, string vesSeaPath) => throw new NotImplementedException();
        public void ExtractDir(string vesSeaPath, string dirPath) => throw new NotImplementedException();
    }
}
