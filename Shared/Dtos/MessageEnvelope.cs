using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class MessageEnvelope<MessageRequest>
    {
        //public string ExchangeType { get; set; } // direct | fanout | topic
        public string ExchangeName { get; set; } // test.exchange.1 | test.exchange.2 | test.exchange.3
        public string? RoutingKey { get; set; } // cola-A | cola-B | cola-C
        public MessageRequest Payload { get; set; }
    }

}
