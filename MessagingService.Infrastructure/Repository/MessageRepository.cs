using AutoMapper;
using MessagingService.Application.Abstract_Services;
using MessagingService.Domain.Entities.Aggregates;
using MessagingService.Domain.ValueObjects;
using MessagingService.Infrastructure.Entities;
using MessagingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MessagingService.Infrastructure.Repository
{
    public class MessageRepository : IMessageRepository
    {
        private readonly MessagingDbContext _db;
        private readonly IMapper _mapper;

        public MessageRepository(MessagingDbContext db, IMapper mapper)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task AddMessage(Message message)
        {
            var entity = _mapper.Map<MessageEntity>(message);
            try
            {
                await _db.Messages.AddAsync(entity);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while adding the message. Exception Message: {ex.Message}", ex);
            }
        }

        public async Task<Message?> GetMessageById(Guid id)
        {
            var entity = await _db.Messages.FindAsync(id);
            return entity is null ? null : ToDomain(entity);
        }

        public async Task<ICollection<Message>> GetMessagesByConversationId(Guid conversationId)
        {
            var entities = await _db.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            return entities.Select(ToDomain).ToList();
        }

        private static Message ToDomain(MessageEntity entity)
        {
            return new Message(
                new MessageId(entity.Id),
                new ConversationId(entity.ConversationId),
                new UserId(entity.SenderId),
                new MessageContent(entity.Content));
        }
    }
}
