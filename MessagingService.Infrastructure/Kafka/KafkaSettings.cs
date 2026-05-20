namespace MessagingService.Infrastructure.Kafka
{
    public sealed class KafkaSettings
    {
        public string? BootstrapServers { get; init; }
        public string? MessageSentTopic { get; init; }
        public string? ClientId { get; init; }
        public string? SecurityProtocol { get; init; }
        public string? SaslMechanism { get; init; }
        public string? SaslUsername { get; init; }
        public string? SaslPassword { get; init; }
        public int MessageTimeoutMs { get; init; } = 10000;
    }
}
