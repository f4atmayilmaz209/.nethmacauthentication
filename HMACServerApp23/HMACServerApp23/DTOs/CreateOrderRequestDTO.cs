using System.ComponentModel.DataAnnotations;

namespace HMACServerApp23.DTOs
{
    public class CreateOrderRequestDTO
    {
        [Required]
        [MaxLength(50)]
        public string OrderReference { get; set; } = default!;
        [Range(1,double.MaxValue)]
        public decimal Amount { get; set; }
        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "INR";
        [Required]
        [MaxLength(100)]
        public string CustomerId { get; set; } = default!;
    }
}
