using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class MessageConfig : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Content).IsRequired();
            builder.Property(x => x.IsRead).IsRequired();
            builder.Property(x => x.ChatBoxId).IsRequired();
            builder.Property(x => x.SenderId).IsRequired();
            builder.HasOne(x => x.ChatBox)
                .WithMany(c => c.Messages)
                .HasForeignKey(x => x.ChatBoxId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Sender)
                .WithMany()
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 