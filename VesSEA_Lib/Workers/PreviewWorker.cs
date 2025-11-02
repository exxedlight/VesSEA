using Microsoft.WindowsAPICodePack.Shell;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using VesSEA_Lib.Models;
using Image = SixLabors.ImageSharp.Image;

namespace VesSEA_Lib.Workers
{
    public static class PreviewWorker
    {

        private static readonly string PreviewBaseIconsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Icons");
        private static readonly string TempDirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Temp");
        private static readonly string PreviewsFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Previews");

        public static string? MakeFromRealPath(string? path, int size = 128)
        {
            if (path == null || !File.Exists(path)) return null;

            var ext = Path.GetExtension(path).ToLower();
            FileType type = FileMeta.DetermineType(ext);

            return type switch
            {
                FileType.Image => _FromImage(path, size),
                FileType.Video => _FromVideo(path, size),

                //  for else types => use basic icons from presaved sources
                _ => _FromBaseType(type)
            };
        }

        public static string? MakeFromStream(string path, int size = 128)
        {
            if (!FileStreamExists(path)) return null;

            string tempFile = Guid.NewGuid().ToString() + ".tmp";
            string tempPath = Path.Combine(TempDirectoryPath, tempFile);

            Directory.CreateDirectory(TempDirectoryPath);

            try
            {
                // Copy ADS to temp file
                using (var src = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (var dst = File.Create(tempPath))
                {
                    src.CopyTo(dst);
                }

                return _FromImage(tempPath, size) 
                    ?? _FromVideo(tempPath, size) 
                    ?? _FromBaseType(FileType.Unknown)  //  else file ==> unknown || ADS don`t save types!
                    ?? null;
            }
            finally
            {
                //  Remove temp file
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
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


        #region PREVIEW CREATION ON TYPES METHODS
        private static string? _FromImage(string path, int size = 128)
        {
            try
            {
                using var image = SixLabors.ImageSharp.Image.Load(path);
                image.Mutate(x => x.Resize(size, size));

                Directory.CreateDirectory(PreviewsFolderPath);
                var fileName = Guid.NewGuid().ToString("N") + ".png";
                var fullPath = Path.Combine(PreviewsFolderPath, fileName);

                image.SaveAsPng(fullPath);
                return fileName;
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

                    //var previewDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Preview");
                    
                    Directory.CreateDirectory(PreviewsFolderPath);
                    var fileName = Guid.NewGuid().ToString("N") + ".png";
                    var fullPath = Path.Combine(PreviewsFolderPath, fileName);

                    image.SaveAsPng(fullPath);
                    return fileName;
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


        private static byte[] _FromImageAsBytes(string path, int size = 128)
        {
            try
            {
                using var image = SixLabors.ImageSharp.Image.Load(path);
                image.Mutate(x => x.Resize(size, size));

                using var ms = new MemoryStream();
                image.SaveAsPng(ms);
                return ms.ToArray();
            }
            catch
            {
                return File.ReadAllBytes(Path.Combine(PreviewBaseIconsPath, "unknown.png"));
            }
        }

        private static byte[] _FromVideoAsBytes(string path, int size = 128)
        {
            #pragma warning disable CA1416
            try
            {
                using var shellFile = ShellFile.FromFilePath(path);
                using var originalBitmap = shellFile.Thumbnail.MediumBitmap;

                var rect = new System.Drawing.Rectangle(0, 0, originalBitmap.Width, originalBitmap.Height);
                var bitmapData = originalBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    var byteCount = Math.Abs(bitmapData.Stride) * bitmapData.Height;
                    var pixelData = new byte[byteCount];
                    Marshal.Copy(bitmapData.Scan0, pixelData, 0, byteCount);

                    using var image = Image.LoadPixelData<Bgra32>(pixelData, originalBitmap.Width, originalBitmap.Height);
                    image.Mutate(x => x.Resize(size, size));

                    using var ms = new MemoryStream();
                    image.SaveAsPng(ms);
                    return ms.ToArray();
                }
                finally
                {
                    originalBitmap.UnlockBits(bitmapData);
                }
            }
            catch
            {
                return File.ReadAllBytes(Path.Combine(PreviewBaseIconsPath, "unknown.png"));
            }
            #pragma warning restore CA1416
        }



        public static string? _FromBaseType(FileType type)
        {
            return type switch
            {
                FileType.Image => Path.Combine(PreviewBaseIconsPath, "image.png"),
                FileType.Video => Path.Combine(PreviewBaseIconsPath, "video.png"),
                FileType.Audio => Path.Combine(PreviewBaseIconsPath, "audio.png"),
                FileType.Document => Path.Combine(PreviewBaseIconsPath, "document.png"),
                FileType.Unknown => Path.Combine(PreviewBaseIconsPath, "unknown.png"),
                _ => null
            };
        }


        public static byte[] GetAsBytes(string path)
        {
            string ext = Path.GetExtension(path);

            FileType filetype = FileMeta.DetermineType(ext);

            switch (filetype)
            {
                case FileType.Image:
                    return _FromImageAsBytes(path);

                case FileType.Video:
                    return _FromVideoAsBytes(path);

                case FileType.Audio:
                    return File.ReadAllBytes(Path.Combine(PreviewBaseIconsPath, "audio.png"));

                case FileType.Document:
                    return File.ReadAllBytes(Path.Combine(PreviewBaseIconsPath, "document.png"));

                case FileType.Unknown:
                default:
                    return File.ReadAllBytes(Path.Combine(PreviewBaseIconsPath, "unknown.png"));
            }
        }

        #endregion
    }
}
