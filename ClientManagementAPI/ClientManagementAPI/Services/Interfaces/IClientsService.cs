using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;

namespace ClientManagementAPI.Services.Interfaces
{
    public interface IClientsService
    {
        Task<ClientResponseDto?> GetByIdAsync(int id);

        Task<IEnumerable<ClientResponseDto>> GetAllAsync();

        Task<ClientResponseDto> CreateAsync(ClientCreateDto dto);

        Task<ClientResponseDto> UpdateAsync(int id, ClientUpdateDto dto);

        Task DeleteAsync(int id);
    }


}
