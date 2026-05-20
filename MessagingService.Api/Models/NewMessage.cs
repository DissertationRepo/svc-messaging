namespace MessagingService.Api.Models
{
    public record NewMessage
    {
        public string? ConversationId { get; init; }
        public string? SenderId { get; init; }
        public string? Content { get; init; }
        public string? ReceiverEmail { get; init; }
    }
}
