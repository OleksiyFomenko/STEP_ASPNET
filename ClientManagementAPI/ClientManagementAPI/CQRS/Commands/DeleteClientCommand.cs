using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{
    public class DeleteClientCommand : IRequest
    {
        public int Id { get; set; }
    }

}
