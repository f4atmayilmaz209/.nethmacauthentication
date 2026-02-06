
using HMACServerApp23.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HMACServerApp23.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpPost("create")]
        public IActionResult Create(CreateOrderRequestDTO dto)
        {
            var clientId = HttpContext.Items["ClientId"]?.ToString();
            return Ok(
                new
                {
                    Message = "Order Created Successfully",
                    ClientId = clientId,
                    OrderReference = dto.OrderReference,
                    Amount = dto.Amount,
                    Currency = dto.Currency
                }
            );
        }

    }
}
