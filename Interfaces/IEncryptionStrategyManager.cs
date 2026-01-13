using EncryptionPOC.Enums;

namespace EncryptionPOC.Interfaces
{
    public interface IEncryptionStrategyManager
    {
        IEncryptionStrategy GetStrategy(EncryptionType encryptionType);
    }
}
