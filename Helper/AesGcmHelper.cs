using System.Security.Cryptography;

namespace EncryptionPOC.Helper
{
    public static class AesGcmHelper
    {
        public static (byte[] cipher, byte[] nonce, byte[] tag) Encrypt(byte[] data, byte[] key)
        {
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] cipher = new byte[data.Length];
            byte[] tag = new byte[16];

            using var aes = new AesGcm(key);
            aes.Encrypt(nonce, data, cipher, tag);

            return (cipher, nonce, tag);
        }
        public static byte[] Decrypt(byte[] cipher, byte[] nonce, byte[] tag, byte[] key)
        {
            byte[] plain = new byte[cipher.Length];
            using var aes = new AesGcm(key);
            aes.Decrypt(nonce, cipher, tag, plain);
            return plain;
        }
    }
}
