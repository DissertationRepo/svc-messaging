using MessagingService.Application.Models;
using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Abstract_Services
{
    public interface IMessageService
    {
        Task<Guid> SendMessageAsync(MessageModel message);
        Task<Message?> GetMessageByIdAsync(Guid id);
        Task<ICollection<Message>> GetMessagesByConversationIdAsync(Guid conversationId);
    }
}
