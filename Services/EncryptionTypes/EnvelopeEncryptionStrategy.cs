using EncryptionPOC.Enums;
using EncryptionPOC.Helper;
using EncryptionPOC.Interfaces;
using EncryptionPOC.Models;
using System.Security.Cryptography;

namespace EncryptionPOC.Services.EncryptionTypes
{
    public class EnvelopeEncryptionStrategy : IEncryptionStrategy
    {
        public EncryptionType EncryptionType => EncryptionType.EnvelopeEncryptionStrategy;
        public byte[] Decrypt(EncryptionResult encryptedData, EncryptionModel model)
        {
            throw new NotImplementedException("Decryption is done on the client using private key.");
        }

        public EncryptionResult Encrypt(byte[] plainData, EncryptionModel model)
        {
            // 1. Generate AES key
            byte[] aesKey = RandomNumberGenerator.GetBytes(32);

            // 2. Encrypt data
            var (cipher, nonce, tag) = AesGcmHelper.Encrypt(plainData, aesKey);

            // 3. Encrypt AES key with RSA public key
            byte[] encryptedAesKey = RsaHelper.EncryptAesKey(aesKey, model.RsaPublicKey);

            return new EncryptionResult
            {
                CipherText = cipher,
                Nonce = nonce,
                Tag = tag,
                EncryptedAesKey = encryptedAesKey
            };
        }
    }
}
