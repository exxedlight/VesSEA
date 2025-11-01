using SixLabors.ImageSharp.Formats.Tga;
using System.Text;
using VesSEA_Lib.Models;
using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Managers
{
    public class VaultManager
    {
        public static void CreateVault(string targetPath, IEnumerable<string> paths, string? pass)
        {
            //  1. Init writers
            using var fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
            using var writer = new BinaryWriter(fs, Encoding.UTF8);

            //  2. Writes count of entries
            writer.Write(paths.Count());

            //  3. Writes all previews and contents
            foreach (string path in paths)
            {
                //  Collect Data
                string name = Path.GetFileName(path);
                byte[] nameBytes = Encoding.UTF8.GetBytes(name);
                byte[] preview = PreviewWorker.GetAsBytes(path);
                byte[] content = File.ReadAllBytes(path);

                //  Encrypt?
                if(!string.IsNullOrWhiteSpace(pass))
                {
                    nameBytes = Encryptor.Encrypt(nameBytes, pass);
                    preview = Encryptor.Encrypt(preview, pass);
                    content = Encryptor.Encrypt(content, pass);
                }

                //  Name    --- int size, byte[]
                writer.Write(nameBytes.Length);
                writer.Write(nameBytes);

                //  Preview --- int size, byte[]
                writer.Write(preview.Length);
                writer.Write(preview);

                //  Content --- int size, byte[]
                writer.Write((long)content.Length);
                writer.Write(content);
            }
        }

        public static List<VaultItem> ReadPreviews(string vaultPath, string? pass)
        {
            try
            {
                using var fs = new FileStream(vaultPath, FileMode.Open, FileAccess.Read);
                using var reader = new BinaryReader(fs, Encoding.UTF8);

                int count = reader.ReadInt32();                     //  read count of files in vault

                List<VaultItem> items = new List<VaultItem>();


                for(int i = 0; i < count; i++)
                {
                    VaultItem newItem = new VaultItem();

                    //  name
                    int nameSize = reader.ReadInt32();
                    byte[] name = reader.ReadBytes(nameSize);

                    //  preview
                    int previewSize = reader.ReadInt32();
                    byte[] preview = reader.ReadBytes(previewSize);

                    //  content - SKIP, but remember contentOffset
                    newItem.contentOffset = fs.Position;               //  content size begin
                    long contentSize = reader.ReadInt64();
                    fs.Seek(contentSize, SeekOrigin.Current);

                    //  ITEM UPDATE
                    bool decryptNeeded = !string.IsNullOrWhiteSpace(pass);
                    newItem._name = decryptNeeded ? Encryptor.Decrypt(name, pass!) : name;
                    newItem._preview = decryptNeeded ? Encryptor.Decrypt(preview, pass!) : preview;
                    //  --  Contennt skipped, stands null

                    

                    items.Add(newItem);
                }

                return items;
            }
            catch
            {
                Environment.Exit(-1);
                return null;
            }
        }
    }
}
