using AutoMapper;
using MessagingService.Api.Models;
using MessagingService.Application.Models;

namespace MessagingService.Api.Mappings
{
    public class NewMessageMapping : Profile
    {
        public NewMessageMapping()
        {
            CreateMap<NewMessage, MessageModel>()
                .ConstructUsing(src => new MessageModel(src.ConversationId!, src.SenderId!, src.Content!, src.ReceiverEmail));
        }
    }
}
