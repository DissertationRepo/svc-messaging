using AutoMapper;
using MessagingService.Domain.Entities.Aggregates;
using MessagingService.Infrastructure.Entities;

namespace MessagingService.Infrastructure.Mappings
{
    public class DomainConversationMapping : Profile
    {
        public DomainConversationMapping()
        {
            CreateMap<Conversation, ConversationEntity>()
                .ConvertUsing(src => CreateInfrastructureConversation(src));
        }

        private ConversationEntity CreateInfrastructureConversation(Conversation src)
        {
            return new ConversationEntity
            {
                Id = src.Id.Value,
                Title = src.Title,
                CreatedAt = src.CreatedAt,
                UpdatedAt = src.UpdatedAt,
                Participants = src.Participants.Select(p => new ParticipantEntity
                {
                    Id = p.Id.Value,
                    ConversationId = p.ConversationId.Value,
                    UserId = p.UserId.Value,
                    JoinedAt = p.JoinedAt
                }).ToList()
            };
        }
    }
}
