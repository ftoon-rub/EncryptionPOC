namespace EncryptionPOC.Models
{
    public class EncryptionResult
    {
        public byte[] CipherText { get; set; }
        public byte[] Nonce { get; set; }
        public byte[] Tag { get; set; }
        public byte[]? Hash { get; set; }
        public byte[]? Salt { get; set; }
        public byte[]? EncryptedAesKey { get; set; }
    }
}
