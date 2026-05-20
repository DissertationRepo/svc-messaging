using MessagingService.Domain.Entities.ChildEntities;
using MessagingService.Domain.ValueObjects;

namespace MessagingService.Domain.Entities.Aggregates;

public sealed class Conversation
{
    private readonly List<Participant> _participants = new();

    public ConversationId Id { get; }
    public string? Title { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public IReadOnlyCollection<Participant> Participants => _participants.AsReadOnly();

    public Conversation(ConversationId id, string? title)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Title = NormalizeTitle(title);
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Conversation Create(string? title)
    {
        return new Conversation(ConversationId.New(), title);
    }

    public static Conversation Rehydrate(
        ConversationId id,
        string? title,
        DateTime createdAt,
        DateTime updatedAt,
        IEnumerable<Participant> participants)
    {
        var conversation = new Conversation(id, title)
        {
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        foreach (var participant in participants)
        {
            conversation._participants.Add(participant);
        }

        return conversation;
    }

    public Participant AddParticipant(Guid userId)
    {
        var participant = Participant.Create(Id.Value, userId);
        _participants.Add(participant);
        UpdatedAt = DateTime.UtcNow;
        return participant;
    }

    public void UpdateTitle(string? title)
    {
        Title = NormalizeTitle(title);
        UpdatedAt = DateTime.UtcNow;
    }

    private static string? NormalizeTitle(string? title)
    {
        return string.IsNullOrWhiteSpace(title) ? null : title.Trim();
    }
}
