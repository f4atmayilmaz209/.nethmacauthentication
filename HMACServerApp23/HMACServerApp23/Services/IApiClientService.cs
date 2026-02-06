using HMACServerApp23.DTOs;
using HMACServerApp23.Entities;
using HMACServerApp23.DTOs;
using HMACServerApp23.Entities;

namespace HMACServerApp23.Services
{
    public interface IApiClientService
    {
        Task<RegisterClientResponseDTO> RegisterAsync(RegisterClientRequestDTO Dto);

        Task<ApiClient?> GetActiveClientAsync(string clientId);

        Task<string?> GetClientSecretAsync(string EncryptedSecretKey);
    }
}
