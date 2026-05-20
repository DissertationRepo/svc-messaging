using AutoMapper;
using MessagingService.Api.Models;
using MessagingService.Domain.Entities.Aggregates;
using MessagingService.Domain.Entities.ChildEntities;

namespace MessagingService.Api.Mappings
{
    public class DomainResponseMapping : Profile
    {
        public DomainResponseMapping()
        {
            CreateMap<Conversation, ConversationResponse>()
                .ConvertUsing(src => new ConversationResponse
                {
                    Id = src.Id.Value.ToString(),
                    Title = src.Title,
                    CreatedAt = src.CreatedAt,
                    UpdatedAt = src.UpdatedAt,
                    Participants = src.Participants.Select(p => new ParticipantResponse
                    {
                        Id = p.Id.Value.ToString(),
                        ConversationId = p.ConversationId.Value.ToString(),
                        UserId = p.UserId.Value.ToString(),
                        JoinedAt = p.JoinedAt
                    }).ToList()
                });

            CreateMap<Participant, ParticipantResponse>()
                .ConvertUsing(src => new ParticipantResponse
                {
                    Id = src.Id.Value.ToString(),
                    ConversationId = src.ConversationId.Value.ToString(),
                    UserId = src.UserId.Value.ToString(),
                    JoinedAt = src.JoinedAt
                });

            CreateMap<Message, MessageResponse>()
                .ConvertUsing(src => new MessageResponse
                {
                    Id = src.Id.Value.ToString(),
                    ConversationId = src.ConversationId.Value.ToString(),
                    SenderId = src.SenderId.Value.ToString(),
                    Content = src.Content.Value,
                    Timestamp = src.Timestamp
                });
        }
    }
}
