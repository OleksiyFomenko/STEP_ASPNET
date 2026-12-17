using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{
    public record DeleteClientCommand(int Id) : IRequest;

}
