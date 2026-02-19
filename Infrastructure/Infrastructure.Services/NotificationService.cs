using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public Task EnviarAsync(Guid userId, string mensagem)
        {
            _logger.LogInformation(
                "Notificação enviada para usuário {UserId}: {Mensagem}",
                userId, mensagem);

            return Task.CompletedTask;
        }
    }
}
