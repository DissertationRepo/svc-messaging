namespace MessagingService.Domain.ValueObjects;

public sealed record MessageId
{
    public Guid Value { get; }

    public MessageId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("MessageId cannot be empty.", nameof(value));
        }

        Value = value;
    }

    public static MessageId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(MessageId id) => id.Value;
}
