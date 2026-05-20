using AutoMapper;
using MessagingService.Domain.Entities.Aggregates;
using MessagingService.Infrastructure.Entities;

namespace MessagingService.Infrastructure.Mappings
{
    public class DomainMessageMapping : Profile
    {
        public DomainMessageMapping()
        {
            CreateMap<Message, MessageEntity>()
                .ConvertUsing(src => CreateInfrastructureMessage(src));
        }

        private MessageEntity CreateInfrastructureMessage(Message src)
        {
            return new MessageEntity
            {
                Id = src.Id.Value,
                ConversationId = src.ConversationId.Value,
                SenderId = src.SenderId.Value,
                Content = src.Content.Value,
                Timestamp = src.Timestamp
            };
        }
    }
}
