using System.Text.Json;
using Confluent.Kafka;
using MessagingService.Application.Abstract_Services;
using MessagingService.Application.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MessagingService.Infrastructure.Kafka
{
    public sealed class KafkaMessageEventPublisher : IMessageEventPublisher, IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly KafkaSettings _settings;
        private readonly ILogger<KafkaMessageEventPublisher> _logger;
        private bool _disposed;

        public KafkaMessageEventPublisher(IOptions<KafkaSettings> options, ILogger<KafkaMessageEventPublisher> logger)
        {
            _settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            if (string.IsNullOrWhiteSpace(_settings.BootstrapServers))
            {
                throw new InvalidOperationException("Kafka:BootstrapServers is not configured.");
            }
            if (string.IsNullOrWhiteSpace(_settings.MessageSentTopic))
            {
                throw new InvalidOperationException("Kafka:MessageSentTopic is not configured.");
            }

            var config = new ProducerConfig
            {
                BootstrapServers = _settings.BootstrapServers,
                ClientId = _settings.ClientId ?? "messaging-service-producer",
                EnableIdempotence = true,
                Acks = Acks.All,
                MessageTimeoutMs = _settings.MessageTimeoutMs
            };

            if (!string.IsNullOrWhiteSpace(_settings.SecurityProtocol)
                && Enum.TryParse<SecurityProtocol>(_settings.SecurityProtocol, true, out var protocol))
            {
                config.SecurityProtocol = protocol;
            }
            if (!string.IsNullOrWhiteSpace(_settings.SaslMechanism)
                && Enum.TryParse<SaslMechanism>(_settings.SaslMechanism, true, out var mechanism))
            {
                config.SaslMechanism = mechanism;
            }
            if (!string.IsNullOrWhiteSpace(_settings.SaslUsername))
            {
                config.SaslUsername = _settings.SaslUsername;
            }
            if (!string.IsNullOrWhiteSpace(_settings.SaslPassword))
            {
                config.SaslPassword = _settings.SaslPassword;
            }

            _producer = new ProducerBuilder<string, string>(config)
                .SetErrorHandler((_, e) => _logger.LogError("Kafka producer error: {Reason}", e.Reason))
                .Build();
        }

        public async Task PublishMessageSentAsync(MessageSentEvent messageSentEvent, CancellationToken cancellationToken = default)
        {
            if (messageSentEvent is null)
            {
                throw new ArgumentNullException(nameof(messageSentEvent));
            }

            var payload = JsonSerializer.Serialize(messageSentEvent);
            var kafkaMessage = new Message<string, string>
            {
                Key = messageSentEvent.ConversationId,
                Value = payload
            };

            try
            {
                var result = await _producer.ProduceAsync(_settings.MessageSentTopic!, kafkaMessage, cancellationToken);
                _logger.LogInformation(
                    "Published MessageSentEvent {MessageId} to {Topic} partition {Partition} offset {Offset}",
                    messageSentEvent.MessageId,
                    result.Topic,
                    result.Partition.Value,
                    result.Offset.Value);
            }
            catch (ProduceException<string, string> ex)
            {
                _logger.LogError(ex, "Failed to publish MessageSentEvent {MessageId}: {Reason}",
                    messageSentEvent.MessageId, ex.Error.Reason);
                throw;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                _producer.Flush(TimeSpan.FromSeconds(5));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error while flushing Kafka producer during dispose.");
            }
            finally
            {
                _producer.Dispose();
                _disposed = true;
            }
        }
    }
}
