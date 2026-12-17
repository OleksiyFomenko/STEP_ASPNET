using ClientManagementAPI.CQRS.Notification;
using MediatR;

namespace ClientManagementAPI.CQRS.Handlers
{
    public class SendWelcomeEmailHandler
    : INotificationHandler<ClientCreatedNotification>
    {
        private readonly ILogger<SendWelcomeEmailHandler> _logger;

        public SendWelcomeEmailHandler(
            ILogger<SendWelcomeEmailHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(
            ClientCreatedNotification notification,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Welcome email should be sent to {Email}",
                notification.Email
            );

            return Task.CompletedTask;
        }
    }
}
