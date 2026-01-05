using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class RabbitConsumerConfig
    {
        public string Queue { get; set; }
        public ushort PrefetchCount { get; set; }
        public ConsoleColor Color { get; set; } = ConsoleColor.White;
    }
}
