using System.ComponentModel.DataAnnotations;

namespace HMACServerApp23.Entities
{
    public class ApiClientNonce
    {
        public long Id { get; set; }
        [Required]
        public int ApiClientId { get; set; } //FK
        public ApiClient ApiClient { get; set; } = default!;
        [Required, MaxLength(100)]
        public string Nonce { get; set; } = default!;
        public DateTime TimestampUtc { get; set; }
        public DateTime ExpiresUtc { get; set; }

    }
}
