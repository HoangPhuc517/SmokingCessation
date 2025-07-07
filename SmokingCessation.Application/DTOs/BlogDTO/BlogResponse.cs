using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.DTOs.BlogDTO
{
    public class BlogResponse
    {
        public Guid Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTimeOffset? DeletedTime { get; set; }
        public string? DeletedBy { get; set; }

        public bool IsDeleted;
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Image { get; set; }
        public int CommentsCount { get; set; }
        public Guid UserId { get; set; }
        public ICollection<BlogCommentModel> BlogComments { get; set; } = new List<BlogCommentModel>();
    }

    public class BlogCommentModel
    {
        public Guid Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTimeOffset? DeletedTime { get; set; }
        public string? DeletedBy { get; set; }

        public bool IsDeleted;
        public string CommentText { get; set; }
        public Guid? ParentID { get; set; }
        public Guid UserId { get; set; }
    }
}
