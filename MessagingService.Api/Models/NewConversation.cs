namespace MessagingService.Api.Models
{
    public record NewConversation
    {
        public string? Title { get; init; }
        public ICollection<string>? ParticipantUserIds { get; init; }
    }
}
