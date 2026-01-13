using EncryptionPOC.Enums;
using EncryptionPOC.Interfaces;

namespace EncryptionPOC.Services
{
    public class EncryptionStrategyManager : IEncryptionStrategyManager
    {
        public Dictionary<EncryptionType,IEncryptionStrategy> EncryptionStrategies { get; set; }

        public EncryptionStrategyManager(IEnumerable<IEncryptionStrategy> encryptionStrategies)
        {
            EncryptionStrategies = encryptionStrategies.ToDictionary(s => s.EncryptionType);
        }
        public IEncryptionStrategy GetStrategy(EncryptionType encryptionType)
        {
            if (EncryptionStrategies.TryGetValue(encryptionType, out var strategy))
            {
                return strategy;
            }
            throw new NotSupportedException($"Encryption strategy '{encryptionType}' is not supported.");
        }
    }
}
