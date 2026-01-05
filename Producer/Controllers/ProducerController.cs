using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Producer.IService;
using Shared.Dtos;
using System.Threading.Tasks;

namespace Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProducerController : ControllerBase
    {
        private readonly IMessagingRabbitMQService _messagingService;

        public ProducerController(IMessagingRabbitMQService messagingService)
        {
            _messagingService = messagingService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] MessageEnvelope<MessageRequest> request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {

                await _messagingService.PublishMessagAsync(request);

                return Ok(new
                {
                    status = "OK",
                    message = "Mensaje enviado correctamente a RabbitMQ"
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Error al enviar el mensaje"
                });
            }

        }
    }
}
