using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace TSFramework.Core.Members.Encode
{
    /// <summary>
    /// [ATTT SEC-CRYP-01/03] RSA 2048.
    /// - Khoá KHÔNG còn hardcode trong source: đọc từ appSettings
    ///   ("RsaPublicKey" / "RsaPrivateKey"). Nên đặt các key này trong file config
    ///   tách khỏi source control (configSource) và bảo vệ như một bí mật.
    /// - Dùng OAEP (RSA-OAEP) thay cho PKCS#1 v1.5 -> chống padding-oracle (Bleichenbacher).
    /// </summary>
    public class RsaEncryptor
    {
        // [ATTT] true = RSA-OAEP (an toàn). Trước đây là false (PKCS#1 v1.5, dễ bị tấn công).
        private const bool UseOaepPadding = true;

        private const string PublicKeyConfigName = "RsaPublicKey";
        private const string PrivateKeyConfigName = "RsaPrivateKey";

        private static string PublicKey => ConfigurationManager.AppSettings[PublicKeyConfigName];
        private static string PrivateKey => ConfigurationManager.AppSettings[PrivateKeyConfigName];

        public static string Encrypt(string plainText)
        {
            int keySize;
            string publicKeyXml;

            GetKeyFromEncryptionString(PublicKey, PublicKeyConfigName, out keySize, out publicKeyXml);

            var encrypted = Encrypt(Encoding.UTF8.GetBytes(plainText), keySize, publicKeyXml);

            return Convert.ToBase64String(encrypted);
        }

        private static byte[] Encrypt(byte[] data, int keySize, string publicKeyXml)
        {
            if (data == null || data.Length == 0) throw new ArgumentException("Data are empty", "data");
            var maxLength = GetMaxDataLength(keySize);
            if (data.Length > maxLength) throw new ArgumentException($"Maximum data length is {maxLength}", "data");
            if (!IsKeySizeValid(keySize)) throw new ArgumentException("Key size is not valid", "keySize");
            if (string.IsNullOrEmpty(publicKeyXml)) throw new ArgumentException("Key is null or empty", "publicKeyXml");

            using (var provider = new RSACryptoServiceProvider(keySize))
            {
                provider.FromXmlString(publicKeyXml);
                return provider.Encrypt(data, UseOaepPadding);
            }
        }

        public static string Decrypt(string encryptedText)
        {
            int keySize;
            string publicAndPrivateKeyXml;

            GetKeyFromEncryptionString(PrivateKey, PrivateKeyConfigName, out keySize, out publicAndPrivateKeyXml);

            var decrypted = Decrypt(Convert.FromBase64String(encryptedText), keySize, publicAndPrivateKeyXml);

            return Encoding.UTF8.GetString(decrypted);
        }

        private static byte[] Decrypt(byte[] data, int keySize, string publicAndPrivateKeyXml)
        {
            if (data == null || data.Length == 0) throw new ArgumentException("Data are empty", "data");
            if (!IsKeySizeValid(keySize)) throw new ArgumentException("Key size is not valid", "keySize");
            if (string.IsNullOrEmpty(publicAndPrivateKeyXml))
                throw new ArgumentException("Key is null or empty", "publicAndPrivateKeyXml");

            using (var provider = new RSACryptoServiceProvider(keySize))
            {
                provider.FromXmlString(publicAndPrivateKeyXml);
                return provider.Decrypt(data, UseOaepPadding);
            }
        }

        private static int GetMaxDataLength(int keySize)
        {
            // OAEP với SHA-1: overhead 42 byte -> tối đa = keySize/8 - 42.
            if (UseOaepPadding) return keySize / 8 - 42;

            return keySize / 8 - 11; // PKCS#1 v1.5
        }

        private static bool IsKeySizeValid(int keySize)
        {
            return keySize >= 384 && keySize <= 16384 && keySize % 8 == 0;
        }

        private static void GetKeyFromEncryptionString(string rawkey, string configName, out int keySize, out string xmlKey)
        {
            keySize = 0;
            xmlKey = "";

            // [ATTT] Không im lặng dùng khoá rỗng/khoá yếu: báo lỗi rõ ràng khi thiếu cấu hình.
            if (string.IsNullOrEmpty(rawkey))
                throw new ConfigurationErrorsException(
                    $"Thiếu cấu hình khoá RSA '{configName}' trong appSettings. " +
                    "Hãy đặt khoá (đã tách khỏi source control) trước khi dùng RsaEncryptor.");

            var keyBytes = Convert.FromBase64String(rawkey);
            var stringKey = Encoding.UTF8.GetString(keyBytes);

            if (!stringKey.Contains("!"))
                throw new FormatException($"Khoá RSA '{configName}' sai định dạng, cần dạng \"{{keySize}}!{{RSAKeyValueXml}}\".");

            var splittedValues = stringKey.Split(new[] { '!' }, 2);

            keySize = int.Parse(splittedValues[0]);
            xmlKey = splittedValues[1];
        }
    }
}
