using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class DailyProgressConfig : IEntityTypeConfiguration<DailyProgress>
    {
        public void Configure(EntityTypeBuilder<DailyProgress> builder)
        {
            builder.ToTable("DailyProgresses");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CigarettesSmoked).IsRequired();
            builder.Property(x => x.HealthStatus).HasMaxLength(255);
            builder.Property(x => x.MoneySaved).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.MoodRating).IsRequired();
            builder.Property(x => x.CravingRating).IsRequired();
            builder.Property(x => x.Triggers).HasMaxLength(255);
            builder.Property(x => x.StartDate).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(1000);
            builder.Property(x => x.UserId).IsRequired();
            builder.HasOne(x => x.User)
                .WithOne(u => u.DailyProgress)
                .HasForeignKey<DailyProgress>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 