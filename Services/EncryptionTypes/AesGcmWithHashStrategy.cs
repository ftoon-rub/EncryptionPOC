using EncryptionPOC.Enums;
using EncryptionPOC.Helper;
using EncryptionPOC.Interfaces;
using EncryptionPOC.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Security.Cryptography;

namespace EncryptionPOC.Services.EncryptionTypes
{
    public class AesGcmWithHashStrategy : IEncryptionStrategy
    {
        public EncryptionType EncryptionType => EncryptionType.AesGcmWithHashStrategy;
        public byte[] Decrypt(EncryptionResult encryptedData, EncryptionModel model)
        {
            return AesGcmHelper.Decrypt(
            encryptedData.CipherText,
            encryptedData.Nonce,
            encryptedData.Tag,
            model.Key);
        }

        public EncryptionResult Encrypt(byte[] plainData, EncryptionModel model)
        {
            var (cipher, nonce, tag) = AesGcmHelper.Encrypt(plainData, model.Key);

            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash;
            using (var hmac = new HMACSHA256(salt))
            {
                hash = hmac.ComputeHash(plainData);
            }

            byte[]? encryptedKey = null;
            if (model.RsaPublicKey != null)
            {
                encryptedKey = RsaHelper.EncryptAesKey(model.Key, model.RsaPublicKey);
            }

            return new EncryptionResult
            {
                CipherText = cipher,
                Nonce = nonce,
                Tag = tag,
                Hash = hash,
                Salt = salt,
                EncryptedAesKey = encryptedKey
            };
        }
    }
}
