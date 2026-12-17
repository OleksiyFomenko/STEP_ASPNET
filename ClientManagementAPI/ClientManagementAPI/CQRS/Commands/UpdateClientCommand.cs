using ClientManagementAPI.DTO.ClientDTO;
using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{
    public record UpdateClientCommand(
     int Id,
     string FullName,
     string Email,
     string Phone
 ) : IRequest<ClientResponseDto>;

}
