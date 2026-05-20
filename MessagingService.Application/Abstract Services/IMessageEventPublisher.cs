using MessagingService.Application.Events;

namespace MessagingService.Application.Abstract_Services
{
    public interface IMessageEventPublisher
    {
        Task PublishMessageSentAsync(MessageSentEvent messageSentEvent, CancellationToken cancellationToken = default);
    }
}
