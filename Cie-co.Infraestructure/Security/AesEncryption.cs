using Cie_co.Aplication.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Security
{
    public class AesEncryption : IAesEncryption
    {
        private byte[] _key;
        private byte[] _iv;

        public void SetkeyIv(string key, string iv)
        {
            // Convertimos a bytes
            _key = Encoding.UTF8.GetBytes(key);

            // Validamos que la Key sea de 16, 24 o 32 bytes
            if (!(_key.Length == 16 || _key.Length == 24 || _key.Length == 32))
                throw new ArgumentException("La clave debe ser de 16, 24 o 32 caracteres");

            // Ajustamos el IV a 16 bytes (AES siempre requiere 16)
            byte[] ivBytes = Encoding.UTF8.GetBytes(iv);
            _iv = new byte[16];
            Array.Copy(ivBytes, _iv, Math.Min(ivBytes.Length, _iv.Length));
        }

        public AesEncryption(string key, string iv)
        {
            // Convertimos a bytes
            _key = Encoding.UTF8.GetBytes(key);

            // Validamos que la Key sea de 16, 24 o 32 bytes
            if (!(_key.Length == 16 || _key.Length == 24 || _key.Length == 32))
                throw new ArgumentException("La clave debe ser de 16, 24 o 32 caracteres");

            // Ajustamos el IV a 16 bytes (AES siempre requiere 16)
            byte[] ivBytes = Encoding.UTF8.GetBytes(iv);
            _iv = new byte[16];
            Array.Copy(ivBytes, _iv, Math.Min(ivBytes.Length, _iv.Length));
        }

        public string Encrypt(string plainText)
        {
            using Aes aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using MemoryStream ms = new();
            using CryptoStream cs = new(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using (StreamWriter sw = new(cs))
            {
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            using Aes aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            byte[] buffer = Convert.FromBase64String(cipherText);

            using MemoryStream ms = new(buffer);
            using CryptoStream cs = new(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader sr = new(cs);
            return sr.ReadToEnd();
        }

        
    }
}
