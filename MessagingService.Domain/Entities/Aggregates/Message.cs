using MessagingService.Domain.ValueObjects;

namespace MessagingService.Domain.Entities.Aggregates;

public sealed class Message
{
    public MessageId Id { get; }
    public ConversationId ConversationId { get; }
    public UserId SenderId { get; }
    public MessageContent Content { get; private set; }
    public DateTime Timestamp { get; }

    public Message(
        MessageId id,
        ConversationId conversationId,
        UserId senderId,
        MessageContent content)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        ConversationId = conversationId ?? throw new ArgumentNullException(nameof(conversationId));
        SenderId = senderId ?? throw new ArgumentNullException(nameof(senderId));
        Content = content ?? throw new ArgumentNullException(nameof(content));
        Timestamp = DateTime.UtcNow;
    }

    public static Message Create(Guid conversationId, Guid senderId, string content)
    {
        return new Message(
            MessageId.New(),
            new ConversationId(conversationId),
            new UserId(senderId),
            new MessageContent(content));
    }
}
