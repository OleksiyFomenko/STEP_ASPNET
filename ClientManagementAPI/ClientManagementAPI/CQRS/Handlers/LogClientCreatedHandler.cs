using ClientManagementAPI.CQRS.Notification;
using MediatR;

namespace ClientManagementAPI.CQRS.Handlers
{
    public class LogClientCreatedHandler
    : INotificationHandler<ClientCreatedNotification>
    {
        private readonly ILogger<LogClientCreatedHandler> _logger;

        public LogClientCreatedHandler(
            ILogger<LogClientCreatedHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(
            ClientCreatedNotification notification,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Client created: {ClientId}, {Email}",
                notification.ClientId,
                notification.Email
            );

            return Task.CompletedTask;
        }
    }
}