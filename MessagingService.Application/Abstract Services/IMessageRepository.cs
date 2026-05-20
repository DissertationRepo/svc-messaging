using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Abstract_Services
{
    public interface IMessageRepository
    {
        Task AddMessage(Message message);
        Task<Message?> GetMessageById(Guid id);
        Task<ICollection<Message>> GetMessagesByConversationId(Guid conversationId);
    }
}
