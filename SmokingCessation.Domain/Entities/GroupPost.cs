using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class GroupPost : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Image { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public int TotalReact { get; set; } = 0;
        public bool IsAnonymous { get; set; }
        public Guid AuthorId { get; set; }
        public Guid GroupId { get; set; }

        public User Author { get; set; }
        public Group Group { get; set; }
        public ICollection<GroupComment> GroupComments { get; set; }
    }
} 