using System.Security.Cryptography;
using System.Text;

namespace ConsoleProtorype
{
    public static class CryptWorker
    {

        public static byte[] Encrypt(byte[] content, string key)
        {
            byte[] keyHash = GetHash(key);

            using var aes = Aes.Create();
            aes.Key = keyHash;
            aes.Mode = CipherMode.CBC;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            using var ms = new MemoryStream();
            ms.Write(aes.IV); // ← сохраняем IV в начало
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                cs.Write(content, 0, content.Length);
            return ms.ToArray();
        }



        public static byte[]? Decrypt(byte[] content, string key)
        {
            /*try
            {*/
                byte[] keyHash = GetHash(key);

                using var aes = Aes.Create();
                aes.Key = keyHash;
                aes.Mode = CipherMode.CBC;

                var iv = content.Take(16).ToArray(); // ← читаем IV
                var data = content.Skip(16).ToArray();

                using var decryptor = aes.CreateDecryptor(aes.Key, iv);
                using var ms = new MemoryStream();
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    cs.Write(data, 0, data.Length);
                return ms.ToArray();
            /*}
            catch
            {
                return null;
            }*/
        }



        public static byte[] GetHash(string input)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;


            string inputPath, outputPath;


            Console.Write("Input file path >> ");
            inputPath = Console.ReadLine()!;

            string originalExt = Path.GetExtension(inputPath);
            string fileName = Path.GetFileNameWithoutExtension(inputPath);


            Console.Write("Output path >> ");
            outputPath = Console.ReadLine()!;


            string encryptedPath = $"{outputPath}{Path.DirectorySeparatorChar}{fileName}_encrypted.vsea";
            byte[] fileEncryptedContent = CryptWorker.Encrypt(File.ReadAllBytes(inputPath), "test_key");
            File.WriteAllBytes(encryptedPath, fileEncryptedContent);

            string decryptedPath = $"{outputPath}{Path.DirectorySeparatorChar}{fileName}_decrypted{originalExt}";
            byte[] decryptedContent = CryptWorker.Decrypt(File.ReadAllBytes(encryptedPath), "test_kem");
            File.WriteAllBytes(decryptedPath, decryptedContent);

            Console.WriteLine("\n\n");
            Console.ReadKey();
        }
    }
}
