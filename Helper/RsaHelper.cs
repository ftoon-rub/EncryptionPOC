using System.Security.Cryptography;

namespace EncryptionPOC.Helper
{
    public static class RsaHelper
    {
        public static byte[] EncryptAesKey(byte[] aesKey, RSA publicKey)
        => publicKey.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);

        public static byte[] DecryptAesKey(byte[] encryptedKey, RSA privateKey)
            => privateKey.Decrypt(encryptedKey, RSAEncryptionPadding.OaepSHA256);
    }
}
