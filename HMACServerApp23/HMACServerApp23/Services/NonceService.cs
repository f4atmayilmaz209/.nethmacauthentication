
using HMACServerApp23.Entities;
using HMACServerApp23.Data;
using HMACServerApp23.Entities;
using HMACServerApp23.Services;
using Microsoft.EntityFrameworkCore;

namespace HMACServerApp23.Services
{
    public class NonceService : INonceService
    {

        private readonly AppDbContext _dbContext;

        public NonceService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Task<int> DeleteExpiredNoncesAsync(DateTime utcNow)
        {
            return _dbContext.ApiClientNonces
                .Where(x => x.ExpiresUtc < utcNow)
                .ExecuteDeleteAsync();
        }

        public Task<bool> IsNonceUsedAsync(int apiClientId, string nonce)
        {
            var utcNow = DateTime.UtcNow;
            return _dbContext.ApiClientNonces
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ApiClientId == apiClientId &&
                    x.Nonce == nonce &&
                    x.ExpiresUtc > utcNow

                );
        }

        public async Task<bool> TryStoreNonceAsync(int apiClientId, string nonce, DateTime requestTimeUtc, DateTime expiresUtc)
        {
            _dbContext.ApiClientNonces.Add(new ApiClientNonce
            {
                ApiClientId = apiClientId,
                Nonce = nonce,
                TimestampUtc = requestTimeUtc,
                ExpiresUtc = expiresUtc
            });

            try
            {
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

    }
}
