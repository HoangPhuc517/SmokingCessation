using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class ChatBoxConfig : IEntityTypeConfiguration<ChatBox>
    {
        public void Configure(EntityTypeBuilder<ChatBox> builder)
        {
            builder.ToTable("ChatBoxes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.CoachId).IsRequired();
            builder.HasOne(x => x.User)
                .WithMany(u => u.ChatBoxes)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Coach)
                .WithMany()
                .HasForeignKey(x => x.CoachId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.Messages)
                .WithOne(m => m.ChatBox)
                .HasForeignKey(m => m.ChatBoxId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 