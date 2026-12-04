using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;

namespace ClientManagementAPI.Repository.Interfaces
{
    public interface IClientsRepository
    {
        Task<Client?> GetByIdAsync(int id);

        Task<IEnumerable<Client>> GetAllAsync();

        Task<Client?> GetByEmailAsync(string email);

        Task AddAsync(Client client);

        Task SaveChangesAsync();

        Task DeleteAsync(Client client);
    }

}
