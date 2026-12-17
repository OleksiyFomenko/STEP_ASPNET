using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Repository.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.CQRS.Queries.QueriesHandlers
{
    public class GetClientByIdQueryHandler
    : IRequestHandler<GetClientByIdQuery, ClientResponseDto?>
    {
        private readonly IClientsRepository _repository;
        private readonly IMapper _mapper;

        public GetClientByIdQueryHandler(
            IClientsRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ClientResponseDto> Handle(
            GetClientByIdQuery request,
            CancellationToken cancellationToken)
        {
            var client = await _repository.GetByIdAsync(request.Id);

            if (client == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.Id} was not found."
                );
            }

            return _mapper.Map<ClientResponseDto>(client);
        }
    }
}