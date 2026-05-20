namespace MessagingService.Infrastructure.Entities;

public sealed class ParticipantEntity
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public Guid UserId { get; set; }
    public DateTime JoinedAt { get; set; }

    public ConversationEntity? Conversation { get; set; }
}
