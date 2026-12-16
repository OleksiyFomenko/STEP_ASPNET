using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.Data;
using ClientManagementAPI.Model;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Commands.Hadlers
{
    public class CreateClientCommandHandler
         : IRequestHandler<CreateClientCommand, int>
    {
        private readonly IClientsRepository _repository;

        public CreateClientCommandHandler(
            IClientsRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(
            CreateClientCommand request,
            CancellationToken cancellationToken)
        {
            var client = new Client
            {
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                RegistrationDate = DateTime.UtcNow
            };

            await _repository.AddAsync(client);

            await _repository.SaveChangesAsync();

            return client.Id;
        }
    }
}