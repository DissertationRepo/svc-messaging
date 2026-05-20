namespace MessagingService.Domain.ValueObjects;

public sealed record ConversationId
{
    public Guid Value { get; }

    public ConversationId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("ConversationId cannot be empty.", nameof(value));
        }

        Value = value;
    }

    public static ConversationId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(ConversationId id) => id.Value;
}
