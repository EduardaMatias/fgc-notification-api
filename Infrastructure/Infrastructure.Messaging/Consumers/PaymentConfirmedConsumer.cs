using MassTransit;
using CrossCutting.Messaging.Events;
using Domain.Interfaces;

namespace Infrastructure.Messaging.Consumers
{
    public class PaymentConfirmedConsumer : IConsumer<PaymentConfirmedEvent>
    {
        private readonly INotificationService _notificationService;

        public PaymentConfirmedConsumer(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task Consume(ConsumeContext<PaymentConfirmedEvent> context)
        {
            var message = context.Message;

            await _notificationService.EnviarAsync(
                message.UserId,
                $"Pagamento {message.PaymentId} aprovado!"
            );
        }
    }
}
