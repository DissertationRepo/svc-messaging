namespace MessagingService.Application.Models
{
    public record ParticipantModel
    {
        private readonly string _conversationId;
        private readonly string _userId;

        public ParticipantModel(string conversationId, string userId)
        {
            _conversationId = conversationId ?? throw new ArgumentNullException(nameof(conversationId));
            _userId = userId ?? throw new ArgumentNullException(nameof(userId));
        }

        public string? Id { get; init; }
        public string ConversationId => _conversationId;
        public string UserId => _userId;
        public DateTime JoinedAt { get; init; }
    }
}
