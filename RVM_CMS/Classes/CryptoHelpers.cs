using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;
using System.Drawing;
using ZXing;
using ZXing.QrCode;

namespace RVM_CMS.Classes
{
    class CryptoHelpers
    {
        // Updated QR generation method with optional width/height
        public static Bitmap GenerateQrBitmap(string text, int targetWidth = 342, int targetHeight = 342)
        {
            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Height = targetHeight,
                    Width = targetWidth,
                    Margin = 2, // increase margin to avoid cutting edges
                    ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
                }
            };

            Bitmap qr = writer.Write(text);

            // Optional: Force resize to exactly match requested size
            Bitmap resized = new Bitmap(targetWidth, targetHeight);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.Clear(Color.White);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(qr, 0, 0, targetWidth, targetHeight);
            }

            return resized;
        }

        // Encrypt string to base64
        public static string EncryptStringToBase64_Aes(string plainText, string passphrase)
        {
            // ... your existing AES encryption code
            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
                rng.GetBytes(iv);
            }

            byte[] key;
            using (var kdf = new Rfc2898DeriveBytes(passphrase, salt, 10000))
            {
                key = kdf.GetBytes(32);
            }

            using (var aes = new AesManaged())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    cs.Write(plainBytes, 0, plainBytes.Length);
                    cs.FlushFinalBlock();

                    byte[] cipherBytes = ms.ToArray();
                    byte[] result = new byte[salt.Length + iv.Length + cipherBytes.Length];
                    Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
                    Buffer.BlockCopy(iv, 0, result, salt.Length, iv.Length);
                    Buffer.BlockCopy(cipherBytes, 0, result, salt.Length + iv.Length, cipherBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

        // Decrypt base64 string
        public static string DecryptStringFromBase64_Aes(string base64Input, string passphrase)
        {
            // ... your existing AES decryption code
            byte[] inputBytes = Convert.FromBase64String(base64Input);

            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            Buffer.BlockCopy(inputBytes, 0, salt, 0, salt.Length);
            Buffer.BlockCopy(inputBytes, salt.Length, iv, 0, iv.Length);

            int cipherLength = inputBytes.Length - salt.Length - iv.Length;
            byte[] cipherBytes = new byte[cipherLength];
            Buffer.BlockCopy(inputBytes, salt.Length + iv.Length, cipherBytes, 0, cipherLength);

            byte[] key;
            using (var kdf = new Rfc2898DeriveBytes(passphrase, salt, 10000))
            {
                key = kdf.GetBytes(32);
            }

            using (var aes = new AesManaged())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.FlushFinalBlock();
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
    }
}
