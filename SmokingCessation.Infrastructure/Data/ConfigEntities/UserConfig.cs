using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Email).HasMaxLength(255).IsRequired();
            builder.Property(x => x.Password).HasMaxLength(255).IsRequired();
            builder.Property(x => x.AvatarUrl).HasMaxLength(255);
            builder.Property(x => x.Phone).HasMaxLength(20);
            builder.Property(x => x.Gender).HasMaxLength(10);
            builder.Property(x => x.Bio).HasMaxLength(1000);
            builder.Property(x => x.AvailablePlan).IsRequired();
            builder.Property(x => x.IsVerify).IsRequired();
            builder.Property(x => x.TotalPoint).IsRequired();
            builder.Property(x => x.CreatedTime).IsRequired();
            builder.Property(x => x.LastUpdatedTime).IsRequired();
            builder.Property(x => x.DeletedTime);
            builder.HasOne(x => x.SmokingProfile)
                .WithOne(sp => sp.User)
                .HasForeignKey<SmokingProfile>(sp => sp.UserId);
        }
    }
} 