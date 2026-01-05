using RabbitMQ.Client;
using Shared.Models;


namespace Consumer.RabbitMQ
{
    public class RabbitMQConnectionFactory
    {
        private readonly RabbitMqSettingsConsumer _settings;

        public RabbitMQConnectionFactory(RabbitMqSettingsConsumer settings)
        {
            _settings = settings;
        }

        public async Task<IConnection> CreateConnectionAsync()
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.User,
                Password = _settings.Password,
                //DispatchConsumersAsync = true
            };

            return await factory.CreateConnectionAsync();
        }
    }
}
