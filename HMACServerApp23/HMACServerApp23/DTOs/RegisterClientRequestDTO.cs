using System.ComponentModel.DataAnnotations;

namespace HMACServerApp23.DTOs
{
    public class RegisterClientRequestDTO
    {
        [Required, MaxLength(200)]
        public string ClientName { get; set; } = default!;
    }
}
