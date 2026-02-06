using HMACServerApp23.Services;
using HMACServerApp23.Services;

namespace HMACServerApp23.BackgroundServices
{
    public class NonceCleanupHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NonceCleanupHostedService> _logger;

        public NonceCleanupHostedService(IServiceProvider serviceProvider, ILogger<NonceCleanupHostedService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken
        )
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var nonces = scope.ServiceProvider
                        .GetRequiredService<INonceService>();
                    var deleted = await nonces
                        .DeleteExpiredNoncesAsync(DateTime.UtcNow);

                    if (deleted > 0)
                    {
                        _logger.LogInformation("Deleted {Count} expired nonces", deleted);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Nonce cleanup failed");
                }
                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }
    }
}
