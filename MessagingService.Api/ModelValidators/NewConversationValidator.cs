using MessagingService.Api.Models;
using FluentValidation;

namespace MessagingService.Api.ModelValidators
{
    public class NewConversationValidator : AbstractValidator<NewConversation>
    {
        public NewConversationValidator()
        {
            RuleFor(x => x.ParticipantUserIds)
                .NotNull().WithMessage("ParticipantUserIds is required.")
                .Must(p => p != null && p.Count >= 1)
                .WithMessage("A conversation must have at least one participant.");

            RuleForEach(x => x.ParticipantUserIds)
                .NotEmpty().WithMessage("Participant userId cannot be empty.")
                .Must(id => Guid.TryParse(id, out _))
                .WithMessage("Participant userId must be a valid GUID.");
        }
    }
}
