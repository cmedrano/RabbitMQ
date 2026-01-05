using Producer.IService;
using Producer.RabbitMQ;
using RabbitMQ.Client;
using Shared.Dtos;
using Shared.Models;
using System.Text;
using System.Text.Json;

namespace Producer.Service
{
    public class MessagingRabbitMQService : IMessagingRabbitMQService
    {
        private readonly RabbitMQProducer _producer;

        public MessagingRabbitMQService(RabbitMQProducer producer)
        {
            _producer = producer;
        }

        // Publicar mensaje en RabbitMQ
        public async Task PublishMessagAsync(MessageEnvelope<MessageRequest> message)
        {

            try
            {
                // Publicar 5 mensaje en RabbitMQ
                for (int i = 1; i <= 5; i++)
                {
                    await _producer.PublishAsync(
                        exchange: message.ExchangeName,
                        //exchangeType: message.ExchangeType,
                        routingKey: message.RoutingKey,
                        message: message.Payload
                    );

                    //await _producer.PublishAsync(
                    //    exchange: "test.exchange.1",
                    //    routingKey: "cola-A",
                    //    message: $"Mensaje {i}: {message.Message}"
                    //);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al publicar el mensaje en RabbitMQ", ex);
            }


        }


    }
}
