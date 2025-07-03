using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class QuitPlanPhraseConfig : IEntityTypeConfiguration<QuitPlanPhrase>
    {
        public void Configure(EntityTypeBuilder<QuitPlanPhrase> builder)
        {
            builder.ToTable("QuitPlanPhrases");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.PhaseNumber).IsRequired();
            builder.Property(x => x.StartDate).IsRequired();
            builder.Property(x => x.EndDate).IsRequired();
            builder.Property(x => x.CigarettesPerDay).IsRequired();
            builder.Property(x => x.QuitPlanId).IsRequired();
            builder.HasOne(x => x.QuitPlan)
                .WithMany(p => p.QuitPlanPhrases)
                .HasForeignKey(x => x.QuitPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 