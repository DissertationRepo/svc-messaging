using AutoMapper;
using MessagingService.Application.Abstract_Services;
using System.Linq;
using MessagingService.Domain.Entities.Aggregates;
using MessagingService.Domain.Entities.ChildEntities;
using MessagingService.Domain.ValueObjects;
using MessagingService.Infrastructure.Entities;
using MessagingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MessagingService.Infrastructure.Repository
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly MessagingDbContext _db;
        private readonly IMapper _mapper;

        public ConversationRepository(MessagingDbContext db, IMapper mapper)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task AddConversation(Conversation conversation)
        {
            var entity = _mapper.Map<ConversationEntity>(conversation);
            try
            {
                await _db.Conversations.AddAsync(entity);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while adding the conversation. Exception Message: {ex.Message}", ex);
            }
        }

        public async Task<Conversation?> GetConversationById(Guid id)
        {
            var entity = await _db.Conversations
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity is null)
            {
                return null;
            }

            return ToDomain(entity);
        }

        public async Task<bool> UpdateConversation(Conversation conversation)
        {
            var existing = await _db.Conversations
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == conversation.Id.Value);

            if (existing is null)
            {
                return false;
            }

            existing.Title = conversation.Title;
            existing.UpdatedAt = conversation.UpdatedAt;

            // Sync participants (add new ones)
            foreach (var participant in conversation.Participants)
            {
                if (!existing.Participants.Any(p => p.Id == participant.Id.Value))
                {
                    existing.Participants.Add(new ParticipantEntity
                    {
                        Id = participant.Id.Value,
                        ConversationId = participant.ConversationId.Value,
                        UserId = participant.UserId.Value,
                        JoinedAt = participant.JoinedAt
                    });
                }
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Conversation>> GetConversationsByUserId(Guid userId)
        {
            var entities = await _db.Conversations
                .Include(c => c.Participants)
                .Where(c => c.Participants.Any(p => p.UserId == userId))
                .ToListAsync();

            if (entities is null || !entities.Any())
            {
                return Enumerable.Empty<Conversation>();
            }

            return entities.Select(ToDomain);
        }

        private static Conversation ToDomain(ConversationEntity entity)
        {
            var participants = entity.Participants.Select(p => Participant.Rehydrate(
                new ParticipantId(p.Id),
                new ConversationId(p.ConversationId),
                new UserId(p.UserId),
                p.JoinedAt));

            return Conversation.Rehydrate(
                new ConversationId(entity.Id),
                entity.Title,
                entity.CreatedAt,
                entity.UpdatedAt,
                participants);
        }
    }
}
