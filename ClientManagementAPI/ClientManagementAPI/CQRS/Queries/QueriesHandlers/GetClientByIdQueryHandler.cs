using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Queries.QueriesHandlers
{
    public class GetClientByIdQueryHandler
    : IRequestHandler<GetClientByIdQuery, ClientResponseDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetClientByIdQueryHandler(
            ApplicationDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ClientResponseDto?> Handle(
            GetClientByIdQuery request,
            CancellationToken cancellationToken)
        {
            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (client == null)
                return null;

            return _mapper.Map<ClientResponseDto>(client);
        }
    }

}
