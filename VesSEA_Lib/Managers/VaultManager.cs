using System.Text;
using VesSEA_Lib.Models;
using VesSEA_Lib.Workers;

namespace VesSEA_Lib.Managers
{
    public class VaultManager
    {
        public static void CreateVault(string targetDirectory, IEnumerable<string> paths, string? pass, Action<string>? log = null)
        {
            //  - Create vault target path as .../targetDirectory/originalDirName_vault.vsea
            string baseDirName = Path.GetFileName(Path.GetDirectoryName(paths.First()) ?? "vault");
            string targetPath = Path.Combine(
                    targetDirectory,
                    $"{baseDirName}.vsea"
                );

            int i = 1;
            while(Path.Exists(targetPath))
            {
                targetPath = Path.Combine(
                    targetDirectory,
                    $"{baseDirName} ({i}).vsea"
                );
                i++;
            }


            //  - Init writers
            using var fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
            using var writer = new BinaryWriter(fs, Encoding.UTF8);

            log?.Invoke($"[VAULT] Vault operation started - {targetPath}");

            //  - Write is encrypted bit
            writer.Write(!string.IsNullOrWhiteSpace(pass));
            log?.Invoke($"[VAULT] Use encryption: {!string.IsNullOrWhiteSpace(pass)}");

            //  - Writes count of entries (int)
            writer.Write(paths.Count());
            log?.Invoke($"[VAULT] Total files: {paths.Count()}");

            //  - Writes all previews and contents
            i = 1;
            foreach (string path in paths)
            {
                //  Collect Data
                string name = Path.GetFileName(path);
                byte[] nameBytes = Encoding.UTF8.GetBytes(name);
                byte[] preview = PreviewWorker.GetAsBytes(path);
                byte[] content = File.ReadAllBytes(path);

                //  Encrypted?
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

                log?.Invoke($"[VAULT] {i++}/{paths.Count()} - {path} - Done");
            }
            log?.Invoke($"[VAULT] Completed! All files saved as {targetPath}");
        }

        public static (List<VaultItem>? items, string? error) ReadVaultBase(string vaultPath, string? pass)
        {
            try
            {
                using var fs = new FileStream(vaultPath, FileMode.Open, FileAccess.Read);
                using var reader = new BinaryReader(fs, Encoding.UTF8);

                bool isEncrypted = reader.ReadBoolean();            //  read is encrypted vault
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
                    if (isEncrypted)
                    {
                        if (string.IsNullOrWhiteSpace(pass))
                        {
                            // Нельзя расшифровать — возвращаем null
                            return (null, "Vault is encrypted, but key was missed");
                        }
                        newItem._name = Encryptor.Decrypt(name, pass);
                        newItem._preview = Encryptor.Decrypt(preview, pass);

                        if(newItem._name == null)
                        {
                            //  Wrong pass
                            return (null, "Key is incorrect!");
                        }
                    }
                    else
                    {
                        newItem._name = name;
                        newItem._preview = preview;
                    }

                    //  --  Contennt skipped, stands null

                    items.Add(newItem);
                }

                return (items, null);
            }
            catch (Exception ex)
            {
                return (null, $"Can`t read vault: {ex.Message}");
            }
        }

        public static VaultItem ReadFileContent(string vaultPath, VaultItem item, string? pass)
        {
            using var fs = new FileStream(vaultPath, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs, Encoding.UTF8);

            bool isEncrypted = reader.ReadBoolean();

            fs.Seek(item.contentOffset!.Value, SeekOrigin.Begin);

            long contentSize = reader.ReadInt64();
            byte[] contentBytes = reader.ReadBytes((int)contentSize);

            item._content = isEncrypted ? Encryptor.Decrypt(contentBytes, pass!) : contentBytes;

            return item;
        }
    }
}
