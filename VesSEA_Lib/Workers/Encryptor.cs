using System.Security.Cryptography;
using System.Text;

namespace VesSEA_Lib.Workers
{
    public static class Encryptor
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
            try
            {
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
            }
            catch (CryptographicException)
            {
                return null;
            }
        }



        public static byte[] GetHash(string input)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }
}
