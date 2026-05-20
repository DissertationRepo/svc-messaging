using System;
using System.Collections.Generic;

namespace MessagingService.Application.Events
{
    public record MessageSentEvent
    {
        public string MessageId { get; init; } = default!;
        public string ConversationId { get; init; } = default!;
        public string SenderId { get; init; } = default!;
        public string Content { get; init; } = default!;
        public DateTime Timestamp { get; init; }
        // Email property will be serialized as "Email" in Kafka payload
        public string? Email { get; init; }
        public ICollection<string> RecipientIds { get; init; } = new List<string>();
    }
}
