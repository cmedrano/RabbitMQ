using Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Consumer.IServices
{
    public interface IRabbitMQConsumerService
    {
        Task StartConsumingAsync(RabbitConsumerConfig config, ConsoleColor color, ILogger<Worker> logger, CancellationToken cancellationToken);
    }
}
