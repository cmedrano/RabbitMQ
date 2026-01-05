using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ExchangeConfig
    {
        public string Name { get; set; }      // Nombre del exchange
        public string Type { get; set; }     // direct, topic, fanout
        public List<QueueConfig> Queues { get; set; }
    }
}
