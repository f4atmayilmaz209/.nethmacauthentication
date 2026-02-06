using HMACServerApp23.Security;
using HMACServerApp23.Services;
using Microsoft.Extensions.Options;

namespace HMACServerApp23.Middlewares
{
    public class HmacValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HmacValidationMiddleware> _logger;

        public HmacValidationMiddleware(RequestDelegate next, ILogger<HmacValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(

            HttpContext context,
            IOptions<HmacOptions> options,
            IHmacHeaderParser parser,
            IHmacSignatureService hmacSignature,
            IApiClientService clients,
            INonceService nonces
        )
        {
            var opt = options.Value;
            if (!opt.Enabled)
            {
                await _next(context);
                return;
            }

            var path = context.Request.Path.Value ?? "";
            if (opt.SkipPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(opt.HeaderName, out var headerValues))
            {
                await Reject(context, StatusCodes.Status401Unauthorized, "Missing HMAC header.");
                return;
            }
            if (!parser.TryParse(headerValues.ToString(), out var hmacHeaderParser))
            {
                await Reject(context, StatusCodes.Status401Unauthorized, "Invalid HMAC header format ");
                return;
            }


            var requestTimeUtc = DateTimeOffset.FromUnixTimeSeconds(hmacHeaderParser.Timestamp).UtcDateTime;
            var nowUtc = DateTime.UtcNow;
            if (requestTimeUtc < nowUtc - opt.AllowedClockSkew || requestTimeUtc > nowUtc + opt.AllowedClockSkew)
            {
                await Reject(context, StatusCodes.Status401Unauthorized, "Timestamp outside allowed");
                return;
            }

            var client = await clients.GetActiveClientAsync(hmacHeaderParser.ClientId);

            if (client is null)
            {

                await Reject(context, StatusCodes.Status401Unauthorized, "Unknown or inactive client");
                return;

            }
            if (client.SecretExpiresUtc.HasValue && client.SecretExpiresUtc.Value <= nowUtc)
            {
                await Reject(context, StatusCodes.Status401Unauthorized, "Client secret expired.");
                return;
            }
            if (await nonces.IsNonceUsedAsync(client.Id, hmacHeaderParser.Nonce))
            {


                await Reject(context, StatusCodes.Status401Unauthorized, "Replay detected.");
                return;
            }


            string bodyHash;
            try
            {
                bodyHash = await hmacSignature.ComputeBodyHashBase64Async(context.Request, opt.MaxBodyBytesToHash);

            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "HMAC body hash failed.");
                await Reject(context, StatusCodes.Status400BadRequest, "Invalid request body.");
                return;
            }


            var stringToSign = hmacSignature.BuildStringToSign(context.Request, bodyHash, hmacHeaderParser.Nonce, hmacHeaderParser.Timestamp);

            var DecryptedSecretKey = await clients.GetClientSecretAsync(client.EncryptedSecretKey);

            if (string.IsNullOrWhiteSpace(DecryptedSecretKey))
            {

                await Reject(context, StatusCodes.Status401Unauthorized, "Client secret unavailable");
                return;

            }


            var expectedSignature = hmacSignature.ComputeSignatureBase64(DecryptedSecretKey, stringToSign);

            if (expectedSignature != hmacHeaderParser.Signature)
            {

                await Reject(context, StatusCodes.Status401Unauthorized, "Invalid signature");
                return;

            }

            var expiresUtc = requestTimeUtc.Add(opt.NonceTtl);
            var stored = await nonces.TryStoreNonceAsync(client.Id, hmacHeaderParser.Nonce, requestTimeUtc, expiresUtc);
            if (!stored)
            {

                await Reject(context, StatusCodes.Status401Unauthorized, "Replay detected");
                return;
            }

            context.Items["ClientId"] = client.ClientId;
            context.Items["ClientName"] = client.ClientName;

            await _next(context);

        }

        private static async Task Reject(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\":\"{message}\"}}");
        }
    }
}
