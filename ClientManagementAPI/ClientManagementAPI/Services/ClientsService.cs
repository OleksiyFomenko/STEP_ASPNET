using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;
using ClientManagementAPI.Repository.Interfaces;
using ClientManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClientManagementAPI.Services
{
    public class ClientsService : IClientsService
    {
        private readonly IClientsRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<ClientsService> _logger;


        public ClientsService(
            IClientsRepository repository,
            IMapper mapper,
            ILogger<ClientsService> logger)

        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ClientResponseDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Getting client with ID {ClientId}",
                id);
            var client = await _repository.GetByIdAsync(id);

            if (client == null)
            {
                _logger.LogWarning(
                    "Client with ID {ClientId} was not found",
                id);

                return null;
            }                

            _logger.LogInformation(
               "Client with ID {ClientId} retrieved successfully",
                id);
            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task<IEnumerable<ClientResponseDto>> GetAllAsync()
        {
            var clients = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<ClientResponseDto>>(clients);
        }

        public async Task<ClientResponseDto> CreateAsync(ClientCreateDto dto)
        {
            var existingClient = await _repository.GetByEmailAsync(dto.Email);

            if (existingClient != null)
            {
                throw new InvalidOperationException(
                    "Client with this email already exists."
                );
            }

            var client = _mapper.Map<Client>(dto);

            client.RegistrationDate = DateTime.UtcNow;

            await _repository.AddAsync(client);

            await _repository.SaveChangesAsync();

            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task<ClientResponseDto> UpdateAsync(
            int id,
            ClientUpdateDto dto)
        {
            var client = await _repository.GetByIdAsync(id);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {id} was not found."
                );
            }

            var existingClient = await _repository.GetByEmailAsync(dto.Email);

            if (existingClient != null && existingClient.Id != id)
            {
                throw new InvalidOperationException(
                    "Client with this email already exists."
                );
            }

            _mapper.Map(dto, client);

            await _repository.SaveChangesAsync();

            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _repository.GetByIdAsync(id);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {id} was not found."
                );
            }

            await _repository.DeleteAsync(client);

            await _repository.SaveChangesAsync();
        }
    }
}