using MessagingService.Api.Models;
using FluentValidation;

namespace MessagingService.Api.ModelValidators
{
    public class AddParticipantValidator : AbstractValidator<AddParticipant>
    {
        public AddParticipantValidator()
        {
            RuleFor(x => x.ConversationId)
                .NotEmpty().WithMessage("ConversationId is required.")
                .Must(id => Guid.TryParse(id, out _)).WithMessage("ConversationId must be a valid GUID.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.")
                .Must(id => Guid.TryParse(id, out _)).WithMessage("UserId must be a valid GUID.");
        }
    }
}
