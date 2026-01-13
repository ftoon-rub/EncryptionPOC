using EncryptionPOC.Enums;
using EncryptionPOC.Interfaces;
using EncryptionPOC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EncryptionPOC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileManagerController : ControllerBase
    {
        public IEncryptionStrategyManager _encryptionStrategyManager { get; set; }

        public FileManagerController(IEncryptionStrategyManager encryptionStrategyManager)
        {
            _encryptionStrategyManager = encryptionStrategyManager;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetSingleAesGcm([FromForm] IFormFile file)
        {
            byte[] fileBytes;

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            var fileInfo = new
            {
                file.FileName,
                file.Length,
                BytesLength = fileBytes.Length
            };
            byte[] key = RandomNumberGenerator.GetBytes(32);
            using RSA rsa = RSA.Create(2048);

            EncryptionModel model = new(key, rsa);
            IEncryptionStrategy strategy = _encryptionStrategyManager.GetStrategy(EncryptionType.SingleAesGcmStrategy);
            
            EncryptionResult encryptedSingle = strategy.Encrypt(fileBytes, model);
            byte[] decryptedSingle = strategy.Decrypt(encryptedSingle, model);

            return Ok(encryptedSingle);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetAesGcmWithHash([FromForm] IFormFile file)
        {
            byte[] fileBytes;

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            var fileInfo = new
            {
                file.FileName,
                file.Length,
                BytesLength = fileBytes.Length
            };
            byte[] key = RandomNumberGenerator.GetBytes(32);
            using RSA rsa = RSA.Create(2048);
            EncryptionModel model = new(key,rsa);

            IEncryptionStrategy strategy = _encryptionStrategyManager.GetStrategy(EncryptionType.AesGcmWithHashStrategy);
            
            EncryptionResult encryptedHash = strategy.Encrypt(fileBytes, model);
            byte[] decryptedHash = strategy.Decrypt(encryptedHash, model);

            return Ok(encryptedHash);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetEnvelopeEncryption([FromForm] IFormFile file)
        {
            byte[] fileBytes;

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            var fileInfo = new
            {
                file.FileName,
                file.Length,
                BytesLength = fileBytes.Length
            };
            byte[] key = RandomNumberGenerator.GetBytes(32);
            using RSA rsa = RSA.Create(2048);
            EncryptionModel model = new(key, rsa);
            IEncryptionStrategy strategy = _encryptionStrategyManager.GetStrategy(EncryptionType.EnvelopeEncryptionStrategy);
            
            EncryptionResult encryptedEnvelope = strategy.Encrypt(fileBytes, model);
            //byte[] decryptedEnvelope = strategy.Decrypt(encryptedEnvelope, model);

            return Ok(encryptedEnvelope);
        }
    }
}
