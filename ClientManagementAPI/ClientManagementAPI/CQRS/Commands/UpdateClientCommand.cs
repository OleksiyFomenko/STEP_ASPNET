using MediatR;

namespace ClientManagementAPI.CQRS.Commands
{
    public class UpdateClientCommand : IRequest
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
