using MessagingService.Application.Abstract_Services;
using MessagingService.Application.Models;
using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;

        public ConversationService(IConversationRepository conversationRepository)
        {
            _conversationRepository = conversationRepository ?? throw new ArgumentNullException(nameof(conversationRepository));
        }

        public async Task<Guid> CreateConversationAsync(ConversationModel newConversation)
        {
            var domainConversation = Conversation.Create(newConversation.Title);

            if (newConversation.Participants is not null)
            {
                foreach (var p in newConversation.Participants)
                {
                    domainConversation.AddParticipant(Guid.Parse(p.UserId));
                }
            }

            await _conversationRepository.AddConversation(domainConversation);
            return domainConversation.Id.Value;
        }

        public Task<Conversation?> GetConversationByIdAsync(Guid id)
        {
            return _conversationRepository.GetConversationById(id);
        }

        public Task<IEnumerable<Conversation>> GetConversationsByUserIdAsync(Guid userId)
        {
            return _conversationRepository.GetConversationsByUserId(userId);
        }

        public async Task<ParticipantModel?> AddParticipantAsync(ParticipantModel participant)
        {
            var conversationId = Guid.Parse(participant.ConversationId);
            var conversation = await _conversationRepository.GetConversationById(conversationId);
            if (conversation is null)
            {
                return null;
            }

            var added = conversation.AddParticipant(Guid.Parse(participant.UserId));
            await _conversationRepository.UpdateConversation(conversation);

            return new ParticipantModel(conversation.Id.Value.ToString(), added.UserId.Value.ToString())
            {
                Id = added.Id.Value.ToString(),
                JoinedAt = added.JoinedAt
            };
        }
    }
}
