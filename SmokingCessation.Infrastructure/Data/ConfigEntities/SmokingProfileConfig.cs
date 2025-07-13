using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class SmokingProfileConfig : IEntityTypeConfiguration<SmokingProfile>
    {
        public void Configure(EntityTypeBuilder<SmokingProfile> builder)
        {
            builder.ToTable("SmokingProfiles");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CigarettesPerDay).IsRequired();
            builder.Property(x => x.CigarettePrice).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.CigarettesPerPack).IsRequired();
            builder.Property(x => x.SmokingYears).IsRequired();
            builder.Property(x => x.Nicotine).HasColumnType("decimal(5,2)").IsRequired(); ;
            builder.Property(x => x.SmokingTriggers).HasMaxLength(500);
            builder.Property(x => x.QuitAttempts).IsRequired();
            builder.Property(x => x.HealthConcerns).HasMaxLength(500);
            builder.Property(x => x.UserId).IsRequired();
            builder.HasOne(x => x.User)
                .WithOne(u => u.SmokingProfile)
                .HasForeignKey<SmokingProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 