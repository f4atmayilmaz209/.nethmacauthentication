namespace HMACServerApp23.Security
{
    public class HmacOptions
    {
        public bool Enabled { get; set; } = true;
        public string HeaderName { get; set; } = "X-HMAC-Authorization";
        public TimeSpan AllowedClockSkew { get; set; } = TimeSpan.FromMinutes(5);
        public TimeSpan NonceTtl { get; set; }=TimeSpan.FromMinutes(10);
        public long MaxBodyBytesToHash { get; set; } = 2 * 1024 * 1024;
        public string[] SkipPaths { get; set; }=Array.Empty<string>();

    }
}
