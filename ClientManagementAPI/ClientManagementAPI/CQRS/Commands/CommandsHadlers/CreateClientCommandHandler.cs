using AutoMapper;
using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.CQRS.Notification;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Policy;

namespace ClientManagementAPI.CQRS.Commands.Hadlers
{
    public class CreateClientCommandHandler
    : IRequestHandler<CreateClientCommand, ClientResponseDto>
    {
        private readonly IClientsRepository _repository;
        private readonly IMapper _mapper;

        private readonly IPublisher _publisher;

        public CreateClientCommandHandler(
            IClientsRepository repository,
            IMapper mapper,
            IPublisher publisher)
        {
            _repository = repository;
            _mapper = mapper;
            _publisher = publisher;
        }


        public async Task<ClientResponseDto> Handle(
            CreateClientCommand request,
            CancellationToken cancellationToken)
        {
            var existingClient =
                await _repository.GetByEmailAsync(request.Email);

            if (existingClient != null)
            {
                throw new InvalidOperationException(
                    "Client with this email already exists."
                );
            }

            var client = new Client
            {
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                RegistrationDate = DateTime.UtcNow
            };

            await _repository.AddAsync(client);

            await _repository.SaveChangesAsync();

            await _publisher.Publish(
                new ClientCreatedNotification(
                    client.Id,
                    client.Email,
                    client.FullName
                ),
                cancellationToken
            );

            return _mapper.Map<ClientResponseDto>(client);
        }
    }
}
