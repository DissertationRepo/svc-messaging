using MessagingService.Api.Models;
using FluentValidation;

namespace MessagingService.Api.ModelValidators
{
    public class NewMessageValidator : AbstractValidator<NewMessage>
    {
        public NewMessageValidator()
        {
            RuleFor(x => x.ConversationId)
                .NotEmpty().WithMessage("ConversationId is required.")
                .Must(id => Guid.TryParse(id, out _)).WithMessage("ConversationId must be a valid GUID.");

            RuleFor(x => x.SenderId)
                .NotEmpty().WithMessage("SenderId is required.")
                .Must(id => Guid.TryParse(id, out _)).WithMessage("SenderId must be a valid GUID.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.")
                .MaximumLength(4000).WithMessage("Content cannot exceed 4000 characters.");
        }
    }
}
