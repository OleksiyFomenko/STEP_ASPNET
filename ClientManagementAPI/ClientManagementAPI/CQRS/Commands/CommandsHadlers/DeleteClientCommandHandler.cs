using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Commands.Hadlers
{
    public class DeleteClientCommandHandler
    : IRequestHandler<DeleteClientCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteClientCommandHandler(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(
            DeleteClientCommand request,
            CancellationToken cancellationToken)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.Id} not found.");
            }

            _context.Clients.Remove(client);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
