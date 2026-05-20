using MessagingService.Domain.ValueObjects;

namespace MessagingService.Domain.Entities.ChildEntities;

public sealed class Participant
{
    public ParticipantId Id { get; }
    public ConversationId ConversationId { get; }
    public UserId UserId { get; }
    public DateTime JoinedAt { get; private set; }

    public Participant(ParticipantId id, ConversationId conversationId, UserId userId)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        ConversationId = conversationId ?? throw new ArgumentNullException(nameof(conversationId));
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
        JoinedAt = DateTime.UtcNow;
    }

    public static Participant Create(Guid conversationId, Guid userId)
    {
        return new Participant(
            ParticipantId.New(),
            new ConversationId(conversationId),
            new UserId(userId));
    }

    public static Participant Rehydrate(
        ParticipantId id,
        ConversationId conversationId,
        UserId userId,
        DateTime joinedAt)
    {
        return new Participant(id, conversationId, userId)
        {
            JoinedAt = joinedAt
        };
    }
}
