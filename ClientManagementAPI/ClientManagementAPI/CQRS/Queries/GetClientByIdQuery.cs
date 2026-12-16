using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Queries
{
    public class GetClientByIdQuery
    : IRequest<ClientResponseDto?>
    {
        public int Id { get; set; }
    }

}
