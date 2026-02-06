using HMACClientApp23;
using System.Text;
using System.Text.Json;

namespace HMACClientApp23
{
    public class Program
    {
        public static async Task Main()
        {
            Console.WriteLine("===HMAC CLIENT DEMO (REPLAY TEST) ===\n");

            var baseUrl = "https://localhost:7201";
            var endpoint = "/api/orders/create";
            var fullUrl = baseUrl + endpoint;
            var clientId = "Client_e142215544cf422e91ebf22e9e8bb11b";
            var secret = "UfAKU819VCVRQAQzRyv421t3ylWQ9VT/yI2RYYY/zkat49eKR5V1TqSYPgu9upXv";

            var order = new CreateOrderRequestDTO
            {
                OrderReference = $"ORD-{DateTime.UtcNow.Ticks}",
                Amount = 1500.75m,
                Currency = "INR",
                CustomerId = "CUST-1001"
            };

            var requestBody = JsonSerializer.Serialize(order);


            var nonce = HMACClientHelper.GenerateNonce();
            var timestamp = HMACClientHelper.GetUnixTimestamp();
            var bodyHash = HMACClientHelper.ComputeBodyHash(requestBody);

            var stringToSign = HMACClientHelper.BuildStringToSign(
                HttpMethod.Post,
                endpoint,
                nonce,
                bodyHash,
                timestamp

            );
            var signature = HMACClientHelper.ComputeSignature(secret, stringToSign);

            var hmacHeader = $"{clientId}|{signature}|{nonce}|{timestamp}";


            using var httpClient = new HttpClient();

            Console.WriteLine("===FIRST REQUEST (EXCEPTED:200 OK) ===");

            await SendRequestAsync(
                httpClient,
                fullUrl,
                requestBody,
                hmacHeader

            );
            Console.WriteLine();
            Console.WriteLine("=== SECOND REQUEST (EXCEPTED :401 REPLAY DETECTED)===");

            await SendRequestAsync(
                httpClient,
                fullUrl,
                requestBody,
                hmacHeader

            );
            Console.WriteLine("\n===DEMO COMPLETE===");


        }
        private static async Task SendRequestAsync(
            HttpClient httpClient,
            string url,
            string body,
            string hmacHeader

        )
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("X-HMAC-Authorization", hmacHeader);
            var response = await httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"HTTP Status:{(int)response.StatusCode}({response.StatusCode})");
            Console.WriteLine("Response:");
            Console.WriteLine(responseBody);
        }
    }
}
