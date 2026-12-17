using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Queries
{
    public record GetAllClientsQuery
     : IRequest<List<ClientResponseDto>>;
}
