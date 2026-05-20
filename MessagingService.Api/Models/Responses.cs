namespace MessagingService.Api.Models
{
    public record ConversationResponse
    {
        public string Id { get; init; } = default!;
        public string? Title { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
        public ICollection<ParticipantResponse> Participants { get; init; } = new List<ParticipantResponse>();
    }

    public record ParticipantResponse
    {
        public string Id { get; init; } = default!;
        public string ConversationId { get; init; } = default!;
        public string UserId { get; init; } = default!;
        public DateTime JoinedAt { get; init; }
    }

    public record MessageResponse
    {
        public string Id { get; init; } = default!;
        public string ConversationId { get; init; } = default!;
        public string SenderId { get; init; } = default!;
        public string Content { get; init; } = default!;
        public DateTime Timestamp { get; init; }
    }
}
