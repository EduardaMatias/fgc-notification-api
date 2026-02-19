using MassTransit;
using CrossCutting.Messaging.Events;
using Domain.Interfaces;
using Infrastructure.Data.Interfaces;
using Microsoft.Extensions.Logging;
using Domain.Enums;

namespace Infrastructure.Messaging.Consumers
{
    public class PaymentConfirmedConsumer : IConsumer<PaymentConfirmedEvent>
    {
        private readonly INotificationService _notificationService;
        private readonly IPagamentoRepository _pagamentoRepository;
        private readonly ILogger<PaymentConfirmedConsumer> _logger;

        public PaymentConfirmedConsumer(INotificationService notificationService, IPagamentoRepository pagamentoRepository, ILogger<PaymentConfirmedConsumer> logger)
        {
            _notificationService = notificationService;
            _pagamentoRepository = pagamentoRepository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentConfirmedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("Recebido evento de confirmação do pagamento {PagamentoId}", message.PaymentId);

            var pagamento = await _pagamentoRepository.BuscarPagamentoPorId(message.PaymentId);

            if (pagamento == null)
            {
                _logger.LogWarning("Pagamento não encontrado: {PagamentoId}", message.PaymentId);
                return;
            }

            pagamento.Status = (int)StatusPagamento.Aprovado;

            await _pagamentoRepository.AtualizarPagamentoAsync(pagamento);

            _logger.LogInformation("Pagamento {PagamentoId} atualizado para Aprovado", message.PaymentId);
        }
    }
}
