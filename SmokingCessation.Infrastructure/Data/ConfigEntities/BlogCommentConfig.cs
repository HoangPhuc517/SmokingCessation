using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class BlogCommentConfig : IEntityTypeConfiguration<BlogComment>
    {
        public void Configure(EntityTypeBuilder<BlogComment> builder)
        {
            builder.ToTable("BlogComments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CommentText).IsRequired();
            builder.Property(x => x.ParentID);
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.PostId).IsRequired();
            builder.HasOne(x => x.User)
                .WithMany(u => u.BlogComments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Post)
                .WithMany(p => p.BlogComments)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ParentComment)
                .WithMany()
                .HasForeignKey(x => x.ParentID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 