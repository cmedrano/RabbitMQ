using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class RabbitMqSettingsProducer
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public List<ExchangeConfig> Exchanges { get; set; } // Lista de exchanges

    }
}
