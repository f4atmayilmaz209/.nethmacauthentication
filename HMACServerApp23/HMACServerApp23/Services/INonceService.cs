namespace HMACServerApp23.Services
{
    public interface INonceService
    {
        Task<bool> IsNonceUsedAsync(int apiClientId, string nonce);

        Task<bool> TryStoreNonceAsync(
            int apiClientId,
            string nonce,
            DateTime requestTimeUtc,
            DateTime expiresUtc
        );
        Task<int> DeleteExpiredNoncesAsync(DateTime utcNow);
    }
}
