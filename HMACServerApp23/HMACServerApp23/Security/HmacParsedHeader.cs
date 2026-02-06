namespace HMACServerApp23.Security
{
    public class HmacParsedHeader
    {
        public string ClientId { get; set; } = default!;
        public string Signature { get; set; } = default!;
        public string Nonce { get; set; } = default!;
        public long Timestamp { get; set; } 
    }
}
