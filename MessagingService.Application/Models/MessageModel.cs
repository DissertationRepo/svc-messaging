namespace MessagingService.Application.Models
{
    public record MessageModel
    {
        private readonly string _conversationId;
        private readonly string _senderId;
        private readonly string _content;
        private readonly string? _receiverEmail;

        public MessageModel(string conversationId, string senderId, string content, string? receiverEmail = null)
        {
            _conversationId = conversationId ?? throw new ArgumentNullException(nameof(conversationId));
            _senderId = senderId ?? throw new ArgumentNullException(nameof(senderId));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _receiverEmail = receiverEmail;
        }

        public string? Id { get; init; }
        public string ConversationId => _conversationId;
        public string SenderId => _senderId;
        public string Content => _content;
        public string? ReceiverEmail => _receiverEmail;
        public DateTime Timestamp { get; init; }
    }
}
