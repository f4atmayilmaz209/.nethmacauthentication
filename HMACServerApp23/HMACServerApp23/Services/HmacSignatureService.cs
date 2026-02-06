
using System.Security.Cryptography;
using System.Text;

namespace HMACServerApp23.Services
{
    public class HmacSignatureService : IHmacSignatureService
    {
        public string BuildStringToSign(HttpRequest request, string bodyHashBase64, string nonce, long unixSeconds)
        {
            var method = request.Method.ToUpperInvariant();
            var pathAndQuery = $"{request.Path}{request.QueryString}";

            return
                $"{method}\n" +
                $"{pathAndQuery}\n" +
                $"{bodyHashBase64}\n" +
                $"{nonce}\n" +
                $"{unixSeconds}";
        }

        public async Task<string> ComputeBodyHashBase64Async(HttpRequest request, long maxBytes)
        {
            if (request.ContentLength.HasValue &&
               request.ContentLength.Value > maxBytes
            )
            {
                throw new InvalidOperationException(
                   "Request body too large for HMAC processing."

                );
            }
            request.EnableBuffering();
            using var ms = new MemoryStream();
            await request.Body.CopyToAsync(ms);

            var bodyBytes = ms.ToArray();

            request.Body.Position = 0;
            var hash = SHA256.HashData(bodyBytes);
            return Convert.ToBase64String(hash);
        }

        public string ComputeSignatureBase64(string DecryptedClientSecret, string stringToSign)
        {
            var DecryptedClientSecretBytes = Convert.FromBase64String(DecryptedClientSecret);
            var stringToSignBytes = Encoding.UTF8.GetBytes(stringToSign);

            using var hmac = new HMACSHA256(DecryptedClientSecretBytes);
            var signatureBytes = hmac.ComputeHash(stringToSignBytes);

            return Convert.ToBase64String(signatureBytes);
        }
    }
}
