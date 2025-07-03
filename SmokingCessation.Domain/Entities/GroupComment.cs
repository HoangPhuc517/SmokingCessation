using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class GroupComment : BaseEntity
    {
        public string CommentText { get; set; }
        public Guid AuthorId { get; set; }
        public Guid PostId { get; set; }
        public Guid? ParentCommentId { get; set; }

        public User Author { get; set; }
        public GroupPost Post { get; set; }
        public GroupComment ParentComment { get; set; }
    }
} 