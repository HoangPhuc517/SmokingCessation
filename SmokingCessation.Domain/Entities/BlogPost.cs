using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class BlogPost : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Image { get; set; }
        public int CommentsCount { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
        public ICollection<BlogComment> BlogComments { get; set; }
    }
} 