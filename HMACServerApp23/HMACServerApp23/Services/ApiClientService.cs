using HMACServerApp23.Data;
using HMACServerApp23.DTOs;
using HMACServerApp23.Entities;
using HMACServerApp23.Security;
using HMACServerApp23.Data;
using HMACServerApp23.DTOs;
using HMACServerApp23.Entities;
using HMACServerApp23.Security;
using HMACServerApp23.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace HMACServerApp23.Services
{
    public class ApiClientService : IApiClientService
    {
        private readonly AppDbContext _dbContext;
        private readonly ISecretProtector _protector;

        public ApiClientService(AppDbContext dbContext, ISecretProtector protector)
        {
            _dbContext = dbContext;
            _protector = protector;
        }

        public Task<ApiClient?> GetActiveClientAsync(string clientId)
        {
            return _dbContext.ApiClients.AsNoTracking()
                .SingleOrDefaultAsync(x => x.ClientId == clientId && x.IsActive);
        }

        public Task<string?> GetClientSecretAsync(string EncryptedSecretKey)
        {
            var DecryptSecretKey = _protector.Unprotect(EncryptedSecretKey);
            return Task.FromResult<string?>(DecryptSecretKey);
        }

        public async Task<RegisterClientResponseDTO> RegisterAsync(RegisterClientRequestDTO dto)
        {
            var clientId = $"Client_{Guid.NewGuid():N}";
            var DecryptSecretKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

            var entity = new ApiClient
            {
                ClientId = clientId,
                ClientName = dto.ClientName,
                EncryptedSecretKey = _protector.Protect(DecryptSecretKey),
                IsActive = true,
                SecretCreatedUtc = DateTime.UtcNow,
            };
            _dbContext.ApiClients.Add(entity);
            await _dbContext.SaveChangesAsync();

            return new RegisterClientResponseDTO
            {
                ClientId = clientId,
                Secret = DecryptSecretKey
            };
        }
    }
}
