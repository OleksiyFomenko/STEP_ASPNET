using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{

    public class CreateClientCommand : IRequest<int>
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
    }

}
