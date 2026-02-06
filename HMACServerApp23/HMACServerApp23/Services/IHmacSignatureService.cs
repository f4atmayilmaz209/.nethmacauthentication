namespace HMACServerApp23.Services
{
    public interface IHmacSignatureService
    {
        Task<string> ComputeBodyHashBase64Async(HttpRequest request, long maxBytes);
        string BuildStringToSign(
            
            HttpRequest request,
            string bodyHashBase64,
            string nonce,
            long unixSeconds         
        );
        string ComputeSignatureBase64(string secret, string stringToSign);
    }
}
