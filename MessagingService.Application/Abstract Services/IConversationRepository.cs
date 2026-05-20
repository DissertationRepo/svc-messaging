using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Abstract_Services
{
    public interface IConversationRepository
    {
        Task AddConversation(Conversation conversation);
        Task<Conversation?> GetConversationById(Guid id);
        Task<IEnumerable<Conversation>> GetConversationsByUserId(Guid userId);
        Task<bool> UpdateConversation(Conversation conversation);
    }
}
