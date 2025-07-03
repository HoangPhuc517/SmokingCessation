using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class GroupCommentConfig : IEntityTypeConfiguration<GroupComment>
    {
        public void Configure(EntityTypeBuilder<GroupComment> builder)
        {
            builder.ToTable("GroupComments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CommentText).IsRequired();
            builder.Property(x => x.AuthorId).IsRequired();
            builder.Property(x => x.PostId).IsRequired();
            builder.Property(x => x.ParentCommentId);
            builder.HasOne(x => x.Author)
                .WithMany(u => u.GroupComments)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Post)
                .WithMany(p => p.GroupComments)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.ParentComment)
                .WithMany()
                .HasForeignKey(x => x.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 