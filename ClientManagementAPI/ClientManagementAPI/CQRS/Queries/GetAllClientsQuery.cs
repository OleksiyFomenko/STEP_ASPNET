using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Queries
{
    public class GetAllClientsQuery
     : IRequest<List<ClientResponseDto>>
    {
    }
}
