using CrossCutting.Messaging.Events;
using Infrastructure.Messaging.Consumers;
using MassTransit;

namespace Infrastructure.Messaging.Configurations
{
    public static class MassTransitConfiguration
    {
        public static void Configure(IBusRegistrationContext context, IRabbitMqBusFactoryConfigurator cfg)
        {
            var rabbitUrl = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "rabbitmq://127.0.0.1/";

            cfg.Message<PaymentConfirmedEvent>(x =>
            {
                x.SetEntityName("payment-confirmed");
            });

            cfg.ReceiveEndpoint("payment-confirmed-queue", e =>
            {
                e.ConfigureConsumer<PaymentConfirmedConsumer>(context);
            });
        }
    }
}
