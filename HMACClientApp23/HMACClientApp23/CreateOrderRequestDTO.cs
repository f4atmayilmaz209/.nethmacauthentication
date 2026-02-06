using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMACClientApp23
{
    public class CreateOrderRequestDTO
    {
        public string OrderReference { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string CustomerId { get; set; } = default!;
    }
}
