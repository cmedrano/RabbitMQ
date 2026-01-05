using Consumer.IServices;
using Consumer.RabbitMQ;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Models;
using System.Drawing;
using System.Text;
using System.Threading.Channels;

namespace Consumer.Services
{
    public class RabbitMQConsumerService : IRabbitMQConsumerService
    {
        private readonly RabbitMQConnectionFactory _factory;
        //private IConnection _connection;
        //private IChannel _channel;

        public RabbitMQConsumerService(RabbitMQConnectionFactory factory)
        {
            _factory = factory;
        }

        // Inicia el consumidor de mensajes
        public async Task StartConsumingAsync(RabbitConsumerConfig config, ConsoleColor color, ILogger<Worker> logger, CancellationToken token)
        {
            var connection = await _factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            await channel.BasicQosAsync(0, config.PrefetchCount, false);

            // Asegura que la cola exista
            await channel.QueueDeclareAsync(
                queue: config.Queue,
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            var consumer = new AsyncEventingBasicConsumer(channel); // Crea el consumidor asíncrono
            // consumer.ReceivedAsync += MessageReceived; // Suscribe el evento de recepción de mensajes

            // Maneja los mensajes recibidos
            consumer.ReceivedAsync += async (_, e) =>
            {
                try
                {
                    var message = Encoding.UTF8.GetString(e.Body.ToArray());
                    var color = Console.ForegroundColor;

                    //Console.ForegroundColor = config.Color;
                    //Console.WriteLine($"[{config.Queue}] {message}");
                    //Console.ResetColor(); 

                    logger.LogInformation($"[Cola {config.Queue}] Mensaje procesado: {message}");

                    await Task.Delay(5000, token); // Simula el procesamiento del mensaje de 5 segundos

                    await channel.BasicAckAsync(e.DeliveryTag, false); // Confirma la recepción del mensaje
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"[{config.Queue}] ERROR: {ex.Message}");
                    logger.LogError(ex, $"[Cola {config.Queue}] Error al procesar el mensaje.");
                    await channel.BasicNackAsync(e.DeliveryTag, false, false); // Rechaza el mensaje en caso de error
                }
                //finally
                //{
                //    Console.ForegroundColor = color;
                //}
            };

            // Inicia el consumo de mensajes
            await channel.BasicConsumeAsync(queue: config.Queue,autoAck: false,consumer: consumer);
        }

        // Maneja los mensajes recibidos
        //private async Task MessageReceived(object sender, BasicDeliverEventArgs e)
        //{
        //    try
        //    {
        //        var message = Encoding.UTF8.GetString(e.Body.ToArray());

        //        Console.WriteLine($"Mensajes Recibidos");
        //        Console.WriteLine($"{message}");

        //        await Task.Delay(13000); 

        //        await _channel.BasicAckAsync(e.DeliveryTag, false); // Confirma la recepción del mensaje
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error: {ex.Message}");
        //        await _channel.BasicNackAsync(e.DeliveryTag, false, false); // Rechaza el mensaje en caso de error
        //    }
        //}
    }



}
