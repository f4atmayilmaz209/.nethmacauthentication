using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HMACClientApp23
{
    public static class HMACClientHelper
    {
        public static string GenerateNonce()
        {
            return Guid.NewGuid().ToString("N");
        }
        public static long GetUnixTimestamp()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public static string ComputeBodyHash(string body)
        {
            if (string.IsNullOrEmpty(body))
                return string.Empty;

            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var hash = SHA256.HashData(bodyBytes);
            return Convert.ToBase64String(hash);


        }
        public static string BuildStringToSign(
             HttpMethod method,
             string pathAndQuery,
             string nonce,
             string bodyHash,
             long timestamp

        )
        {

            return $"{method.Method.ToUpperInvariant()}\n" +
                   $"{pathAndQuery}\n" +
                   $"{bodyHash}\n" +
                   $"{nonce}\n" +
                   $"{timestamp}";
        }
        public static string ComputeSignature(
            string base64Secret,
            string stringToSign
        )
        {
            var keyBytes = Convert.FromBase64String(base64Secret);
            var dataBytes = Encoding.UTF8.GetBytes(stringToSign);

            using var hmac = new HMACSHA256(keyBytes);
            return Convert.ToBase64String(hmac.ComputeHash(dataBytes));
        }




    }
}
