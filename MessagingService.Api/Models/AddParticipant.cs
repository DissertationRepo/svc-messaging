namespace MessagingService.Api.Models
{
    public record AddParticipant
    {
        public string? ConversationId { get; init; }
        public string? UserId { get; init; }
    }
}
