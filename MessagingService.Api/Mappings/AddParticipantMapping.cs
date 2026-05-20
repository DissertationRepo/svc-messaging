using AutoMapper;
using MessagingService.Api.Models;
using MessagingService.Application.Models;

namespace MessagingService.Api.Mappings
{
    public class AddParticipantMapping : Profile
    {
        public AddParticipantMapping()
        {
            CreateMap<AddParticipant, ParticipantModel>()
                .ConstructUsing(src => new ParticipantModel(src.ConversationId!, src.UserId!));
        }
    }
}
