using AutoMapper;
using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.Data;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Commands.Hadlers
{
    public class DeleteClientCommandHandler
    : IRequestHandler<DeleteClientCommand>
    {
        private readonly IClientsRepository _repository;

        public DeleteClientCommandHandler(
            IClientsRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(
        DeleteClientCommand request,
        CancellationToken cancellationToken)
        {
            var client = await _repository.GetByIdAsync(request.Id);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.Id} was not found."
                );
            }

            _repository.DeleteAsync(client);

            await _repository.SaveChangesAsync();
        }
    }
}