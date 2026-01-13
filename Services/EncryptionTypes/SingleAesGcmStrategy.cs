using EncryptionPOC.Enums;
using EncryptionPOC.Helper;
using EncryptionPOC.Interfaces;
using EncryptionPOC.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Reflection;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EncryptionPOC.Services.EncryptionTypes
{
    public class SingleAesGcmStrategy : IEncryptionStrategy
    {
        public EncryptionType EncryptionType => EncryptionType.SingleAesGcmStrategy;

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
                EncryptedAesKey = encryptedKey
            };
        }
    }
}
