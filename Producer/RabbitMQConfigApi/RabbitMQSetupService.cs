using Producer.IService;
using RabbitMQ.Client;
using Shared.Models;

namespace Producer.RabbitMQ
{
    public class RabbitMQSetupService
    {
        private readonly RabbitMqSettingsProducer _settings;

        public RabbitMQSetupService(RabbitMqSettingsProducer settings)
        {
            _settings = settings;
        }

        // Configurar exchanges y colas en RabbitMQ
        public async Task SetupAsync(IChannel channel)
        {
            // Configurar exchanges y colas según la configuración proporcionada
            foreach (var exchange in _settings.Exchanges)
            {
                // Crear Exchange
                await channel.ExchangeDeclareAsync(
                    exchange: exchange.Name,
                    type: exchange.Type,
                    durable: true,
                    autoDelete: false
                );

                // Configurar colas y bindings
                foreach (var queue in exchange.Queues)
                {
                    // Crear cola
                    await channel.QueueDeclareAsync(
                        queue: queue.Name,
                        durable: true,
                        exclusive: false,
                        autoDelete: false
                    );

                    // Vincular cola con exchange usando routing key
                    await channel.QueueBindAsync(
                        queue: queue.Name,
                        exchange: exchange.Name,
                        routingKey: queue.RoutingKey
                    );
                }
            }
        }
    }
}
