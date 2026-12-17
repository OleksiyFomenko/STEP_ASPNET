using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Queries
{
    public record GetClientByIdQuery(int Id)
    : IRequest<ClientResponseDto>;
}
