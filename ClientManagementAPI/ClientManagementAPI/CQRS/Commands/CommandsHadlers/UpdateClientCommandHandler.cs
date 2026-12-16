using ClientManagementAPI.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Commands.CommandsHadlers
{
    public class UpdateClientCommandHandler
    : IRequestHandler<UpdateClientCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateClientCommandHandler(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(
            UpdateClientCommand request,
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

            var emailExists = await _context.Clients
                .AnyAsync(
                    x => x.Email == request.Email &&
                         x.Id != request.Id,
                    cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email is already used by another client.");
            }

            client.FullName = request.FullName;
            client.Email = request.Email;
            client.Phone = request.Phone;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

