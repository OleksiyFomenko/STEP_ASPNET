using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{

    public record CreateClientCommand(
    string FullName,
    string Email,
    string Phone
) : IRequest<ClientResponseDto>;


}
