using MessagingService.Application.Abstract_Services;
using MessagingService.Application.Events;
using MessagingService.Application.Models;
using MessagingService.Domain.Entities.Aggregates;

namespace MessagingService.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IConversationRepository _conversationRepository;
        private readonly IMessageEventPublisher _eventPublisher;

        public MessageService(
            IMessageRepository messageRepository,
            IConversationRepository conversationRepository,
            IMessageEventPublisher eventPublisher)
        {
            _messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
            _conversationRepository = conversationRepository ?? throw new ArgumentNullException(nameof(conversationRepository));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }

        public async Task<Guid> SendMessageAsync(MessageModel message)
        {
            var conversationId = Guid.Parse(message.ConversationId);
            var senderId = Guid.Parse(message.SenderId);

            var conversation = await _conversationRepository.GetConversationById(conversationId)
                ?? throw new InvalidOperationException($"Conversation '{conversationId}' does not exist.");

            var domainMessage = Message.Create(conversationId, senderId, message.Content);
            await _messageRepository.AddMessage(domainMessage);

            var recipients = conversation.Participants
                .Select(p => p.UserId.Value.ToString())
                .Where(id => !string.Equals(id, senderId.ToString(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var evt = new MessageSentEvent
            {
                MessageId = domainMessage.Id.Value.ToString(),
                ConversationId = domainMessage.ConversationId.Value.ToString(),
                SenderId = domainMessage.SenderId.Value.ToString(),
                Content = domainMessage.Content.Value,
                Timestamp = domainMessage.Timestamp,
                // include receiver email if provided on the message model
                Email = message.ReceiverEmail,
                RecipientIds = recipients
            };

            await _eventPublisher.PublishMessageSentAsync(evt);

            return domainMessage.Id.Value;
        }

        public Task<Message?> GetMessageByIdAsync(Guid id)
        {
            return _messageRepository.GetMessageById(id);
        }

        public Task<ICollection<Message>> GetMessagesByConversationIdAsync(Guid conversationId)
        {
            return _messageRepository.GetMessagesByConversationId(conversationId);
        }
    }
}
