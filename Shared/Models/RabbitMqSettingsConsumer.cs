using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class RabbitMqSettingsConsumer
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public List<RabbitConsumerConfig> Consumers { get; set; }
    }
}
