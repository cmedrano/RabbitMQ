using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.Dtos
{
    public class MessageRequest
    {
        [SwaggerIgnore] // Ignora en Swagger
        public Guid OrderId { get; set; } = Guid.NewGuid();

        [Required]
        public string Message { get; set; } = string.Empty;

        [SwaggerIgnore]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
