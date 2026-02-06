
using HMACServerApp23.DTOs;
using HMACServerApp23.Services;

using Microsoft.AspNetCore.Mvc;

namespace HMACServerApp23.Controllers
{
    [Route("api/clients")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly IApiClientService _clients;
        public ClientsController(IApiClientService clients)
        {

            _clients = clients;

        }
        [HttpPost("register")]
        public async Task<ActionResult<RegisterClientResponseDTO>> Register(RegisterClientRequestDTO dto, CancellationToken ct)
        {
            var result = await _clients.RegisterAsync(dto);
            return Ok(result);
        }
    }
}
