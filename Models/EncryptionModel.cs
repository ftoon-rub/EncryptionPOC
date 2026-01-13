using System.Security.Cryptography;

namespace EncryptionPOC.Models
{
    public class EncryptionModel
    {
        public byte[] Key;
        public RSA RsaPublicKey;

        public EncryptionModel(byte[] key, RSA rsaPublicKey)
        {
            Key = key;
            RsaPublicKey = rsaPublicKey;
        }
    }
}
