using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace ClientManagementAPI.CQRS.Queries.QueriesHandlers
{
    public class GetAllClientsQueryHandler
        : IRequestHandler <GetAllClientsQuery, List<ClientResponseDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllClientsQueryHandler(
            ApplicationDbContext context, IMapper mapper)
        { 
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ClientResponseDto>> Handle(
            GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            var clients = await _context.Clients
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            return _mapper.Map<List<ClientResponseDto>>(clients);
        }
    }
}
