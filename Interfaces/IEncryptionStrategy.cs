using EncryptionPOC.Enums;
using EncryptionPOC.Models;

namespace EncryptionPOC.Interfaces
{
    public interface IEncryptionStrategy
    {
        EncryptionType EncryptionType { get; }
        EncryptionResult Encrypt(byte[] plainData, EncryptionModel model);
        byte[] Decrypt(EncryptionResult encryptedData, EncryptionModel model);
    }
}
