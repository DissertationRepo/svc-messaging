namespace MessagingService.Application.Models
{
    public record ConversationModel
    {
        public string? Id { get; init; }
        public string? Title { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
        public ICollection<ParticipantModel>? Participants { get; init; }
    }
}
