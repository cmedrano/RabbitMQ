using Producer.Service;
using RabbitMQ.Client;
using Shared.Models;
using System.Data.Common;
using System.Text;
using System.Text.Json;

namespace Producer.RabbitMQ
{
    public class RabbitMQProducer
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;

        public RabbitMQProducer(RabbitMqSettingsProducer settings)
        {
            // Configurar la conexión a RabbitMQ
            var factory = new ConnectionFactory
            {
                HostName = settings.Host,
                Port = settings.Port,
                UserName = settings.User,
                Password = settings.Password
            };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult(); // Crear la conexión
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult(); // Crear el canal

            var setup = new RabbitMQSetupService(settings); // Servicio para configurar exchanges y colas
            setup.SetupAsync(_channel).Wait(); // Configurar exchanges y colas
        }

        // Método para publicar mensajes
        public async Task PublishAsync(string exchange, string routingKey, object message)
        {
            // Declara exchange si no existe
            //await _channel.ExchangeDeclareAsync(
            //    exchange: exchange,
            //    type: exchangeType,
            //    durable: true,
            //    autoDelete: false
            //);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            await _channel.BasicPublishAsync(
                exchange: exchange,
                routingKey: routingKey,
                body: body
            );
        }
    }
}
