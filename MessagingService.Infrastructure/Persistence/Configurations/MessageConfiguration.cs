using MessagingService.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MessagingService.Infrastructure.Persistence.Configurations;

public sealed class MessageEntityConfiguration : IEntityTypeConfiguration<MessageEntity>
{
    public void Configure(EntityTypeBuilder<MessageEntity> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.ConversationId)
            .IsRequired()
            .HasColumnName("conversation_id");

        builder.Property(x => x.SenderId)
            .IsRequired()
            .HasColumnName("sender_id");

        builder.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(4000)
            .HasColumnName("content");

        builder.Property(x => x.Timestamp)
            .IsRequired()
            .HasColumnName("timestamp");

        builder.HasIndex(x => x.ConversationId);
    }
}
