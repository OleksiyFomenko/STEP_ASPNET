using MediatR;

namespace ClientManagementAPI.CQRS.Notification
{
    public record ClientCreatedNotification(
    int ClientId,
    string Email,
    string FullName
) : INotification;

}
