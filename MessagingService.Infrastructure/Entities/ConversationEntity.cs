namespace MessagingService.Infrastructure.Entities;

public sealed class ConversationEntity
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<ParticipantEntity> Participants { get; set; } = new List<ParticipantEntity>();
    public ICollection<MessageEntity> Messages { get; set; } = new List<MessageEntity>();
}
