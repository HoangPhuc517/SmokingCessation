using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class QuitPlanConfig : IEntityTypeConfiguration<QuitPlan>
    {
        public void Configure(EntityTypeBuilder<QuitPlan> builder)
        {
            builder.ToTable("QuitPlans");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Reason).HasMaxLength(255).IsRequired();
            builder.Property(x => x.StartDate).IsRequired();
            builder.Property(x => x.TargetQuitDate).IsRequired();
            builder.Property(x => x.SuccessRate).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.HasOne(x => x.User)
                .WithMany(u => u.QuitPlans)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.QuitPlanPhrases)
                .WithOne(qp => qp.QuitPlan)
                .HasForeignKey(qp => qp.QuitPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 