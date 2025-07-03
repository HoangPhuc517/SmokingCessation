using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class GroupPostConfig : IEntityTypeConfiguration<GroupPost>
    {
        public void Configure(EntityTypeBuilder<GroupPost> builder)
        {
            builder.ToTable("GroupPosts");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Content).IsRequired();
            builder.Property(x => x.Image).HasMaxLength(255);
            builder.Property(x => x.CreateAt).IsRequired();
            builder.Property(x => x.TotalReact).IsRequired();
            builder.Property(x => x.IsAnonymous).IsRequired();
            builder.Property(x => x.AuthorId).IsRequired();
            builder.Property(x => x.GroupId).IsRequired();
            builder.HasOne(x => x.Author)
                .WithMany(u => u.GroupPosts)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Group)
                .WithMany(g => g.GroupPosts)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.GroupComments)
                .WithOne(c => c.Post)
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 