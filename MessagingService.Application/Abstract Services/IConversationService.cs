using MessagingService.Application.Models;
using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Abstract_Services
{
    public interface IConversationService
    {
        Task<Guid> CreateConversationAsync(ConversationModel newConversation);
        Task<Conversation?> GetConversationByIdAsync(Guid id);
        Task<IEnumerable<Conversation>> GetConversationsByUserIdAsync(Guid userId);
        Task<ParticipantModel?> AddParticipantAsync(ParticipantModel participant);
    }
}
