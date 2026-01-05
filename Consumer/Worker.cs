using Consumer.IServices;
using Microsoft.Extensions.DependencyInjection;
using Shared.Models;
using System.Runtime;

namespace Consumer
{
    public class Worker : BackgroundService
    {
        private readonly RabbitMqSettingsConsumer _settings;
        //private readonly IRabbitMQConsumerService _consumerService;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ConsoleColor[] _colors =
        {
            ConsoleColor.Blue,
            ConsoleColor.Yellow,
            ConsoleColor.Green,
        };

        public Worker(IServiceScopeFactory serviceScopeFactory, RabbitMqSettingsConsumer settings)
        {
            _settings = settings;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Worker>>();

                logger.LogInformation("Worker iniciado");

                var tasks = new List<Task>();

                // Iniciar un consumidor por cada configuración en la lista 
                for (int i = 0; i < _settings.Consumers.Count; i++)
                {
                    var consumerConfig = _settings.Consumers[i]; // Obtener la configuración del consumidor
                    var color = _colors[i % _colors.Length]; // Asignar un color basado en el índice

                    // Iniciar el consumidor en una tarea separada
                    tasks.Add(Task.Run(async () =>
                    {
                        using var scope = _serviceScopeFactory.CreateScope();
                        var consumerService = scope.ServiceProvider.GetRequiredService<IRabbitMQConsumerService>();

                        await consumerService.StartConsumingAsync(consumerConfig, color, logger, stoppingToken);

                    }, stoppingToken));
                }

                // Esperar a que todas las tareas de los consumidores se completen
                await Task.WhenAll(tasks);

                //await _consumerService.StartConsumingAsync(stoppingToken);

                // Mantener el servicio en ejecución hasta que se cancele
                //await Task.Delay(Timeout.Infinite, stoppingToken);
            }

        }


    }
}
