using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Commands.CommandsHadlers
{
    public class UpdateClientCommandHandler
    : IRequestHandler<UpdateClientCommand, ClientResponseDto>
    {
        private readonly IClientsRepository _repository;
        private readonly IMapper _mapper;

        public UpdateClientCommandHandler(
            IClientsRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ClientResponseDto> Handle(
            UpdateClientCommand request,
            CancellationToken cancellationToken)
        {
            var client = await _repository.GetByIdAsync(request.Id);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.Id} was not found."
                );
            }

            var existingClient =
                await _repository.GetByEmailAsync(request.Email);

            if (existingClient != null &&
                existingClient.Id != request.Id)
            {
                throw new InvalidOperationException(
                    "Email is already used by another client."
                );
            }

            client.FullName = request.FullName;
            client.Email = request.Email;
            client.Phone = request.Phone;

            await _repository.SaveChangesAsync();

            return _mapper.Map<ClientResponseDto>(client);
        }
    }
}
