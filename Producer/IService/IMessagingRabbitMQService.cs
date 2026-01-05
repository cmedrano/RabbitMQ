using Shared.Dtos;
using System.Threading.Tasks;

namespace Producer.IService
{
    public interface IMessagingRabbitMQService
    {
        Task PublishMessagAsync(MessageEnvelope<MessageRequest> message);

    }
}
