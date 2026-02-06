using System.ComponentModel.DataAnnotations;

namespace HMACServerApp23.Entities
{
    public class ApiClient
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string ClientId { get; set; } = default!;
        [Required, MaxLength(200)]
        public string ClientName { get; set; } = default!;

        public bool IsActive { get; set; } = true;
        [Required]
        public string EncryptedSecretKey { get; set; } = default!;
        public DateTime SecretCreatedUtc { get; set; } = DateTime.UtcNow;

        public DateTime? SecretExpiresUtc { get; set; }
        [Required]
        public string Algorithm { get; set; } = "HMACSHA256";
    }
}
