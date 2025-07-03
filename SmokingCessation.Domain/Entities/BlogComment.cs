using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class BlogComment : BaseEntity
    {
        public string CommentText { get; set; }
        public Guid? ParentID { get; set; }
        public Guid UserId { get; set; }
        public Guid PostId { get; set; }

        public User User { get; set; }
        public BlogPost Post { get; set; }
        public BlogComment ParentComment { get; set; }
    }
} 