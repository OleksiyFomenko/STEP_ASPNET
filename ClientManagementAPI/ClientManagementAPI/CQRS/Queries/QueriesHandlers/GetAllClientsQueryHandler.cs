using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace ClientManagementAPI.CQRS.Queries.QueriesHandlers
{
    public class GetAllClientsQueryHandler
        : IRequestHandler <GetAllClientsQuery, List<ClientResponseDto>>
    {
        private readonly IClientsRepository _repository;
        private readonly IMapper _mapper;

        public GetAllClientsQueryHandler(
            IClientsRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ClientResponseDto>> Handle(
            GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            var clients = await _repository.GetAllAsync();
            return _mapper.Map<List<ClientResponseDto>>(clients);
        }
    }
}
