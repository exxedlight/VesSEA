using Microsoft.WindowsAPICodePack.Shell;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Image = SixLabors.ImageSharp.Image;

namespace VesSEA_Lib.Workers
{
    public static class PreviewWorker
    {
        public static string? MakePreview(string? path, int size = 128)
        {
            if (path == null || !File.Exists(path)) return null;

            var ext = Path.GetExtension(path).ToLower();

            return ext switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".tiff" or ".webp" => _FromImage(path, size),
                ".mp4" or ".avi" or ".mkv" or ".mov" => _FromVideo(path, size),
                _ => null
            };
        }

        public static string? MakePreviewFromAds(string adsPath, int size = 128)
        {
            if (!FileStreamExists(adsPath)) return null;

            var tempFile = Path.GetTempFileName();
            try
            {
                // Копируем ADS → временный файл
                using (var src = new FileStream(adsPath, FileMode.Open, FileAccess.Read))
                using (var dst = File.Create(tempFile))
                {
                    src.CopyTo(dst);
                }

                // Делаем превью из временного файла
                return MakePreview(tempFile, size);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        private static bool FileStreamExists(string streamPath)
        {
            try
            {
                using var fs = new FileStream(streamPath, FileMode.Open, FileAccess.Read);
                return fs.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private static string? _FromImage(string path, int size = 128)
        {
            try
            {
                using var image = SixLabors.ImageSharp.Image.Load(path);
                image.Mutate(x => x.Resize(size, size));

                using var ms = new MemoryStream();
                image.SaveAsPng(ms);

                return Convert.ToBase64String(ms.ToArray());
            }
            catch
            {
                return null;
            }
        }

        private static string? _FromVideo(string path, int size = 128)
        {
            #pragma warning disable CA1416
            try
            {
                using var shellFile = ShellFile.FromFilePath(path);
                using var originalBitmap = shellFile.Thumbnail.MediumBitmap;

                // Копируем пиксели в управляемый массив
                var rect = new System.Drawing.Rectangle(0, 0, originalBitmap.Width, originalBitmap.Height);
                var bitmapData = originalBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    var byteCount = Math.Abs(bitmapData.Stride) * bitmapData.Height;
                    var pixelData = new byte[byteCount];
                    Marshal.Copy(bitmapData.Scan0, pixelData, 0, byteCount);

                    // Создаём ImageSharp-изображение
                    using var image = Image.LoadPixelData<Bgra32>(pixelData, originalBitmap.Width, originalBitmap.Height);
                    image.Mutate(x => x.Resize(size, size));

                    using var ms = new MemoryStream();
                    image.SaveAsPng(ms);
                    return Convert.ToBase64String(ms.ToArray());
                }
                finally
                {
                    originalBitmap.UnlockBits(bitmapData);
                }
            }
            catch
            {
                return null;
            }
            #pragma warning restore CA1416
        }
    }
}
