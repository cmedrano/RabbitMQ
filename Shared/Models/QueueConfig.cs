using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class QueueConfig
    {
        public string Name { get; set; }        // Nombre de la cola
        public string RoutingKey { get; set; } // Clave de enrutamiento
    }
}
