using AutoMapper;
using MessagingService.Api.Models;
using MessagingService.Application.Models;

namespace MessagingService.Api.Mappings
{
    public class NewConversationMapping : Profile
    {
        public NewConversationMapping()
        {
            CreateMap<NewConversation, ConversationModel>()
                .ConstructUsing(src => CreateConversationModel(src));
        }

        private static ConversationModel CreateConversationModel(NewConversation src)
        {
            return new ConversationModel
            {
                Title = src.Title,
                Participants = src.ParticipantUserIds?
                    .Select(uid => new ParticipantModel(string.Empty, uid))
                    .ToList()
            };
        }
    }
}
