using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class Group : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalMembers { get; set; }
        public bool IsPublic { get; set; }
        public Guid CreateBy { get; set; }

        public User Creator { get; set; }
        public ICollection<GroupMember> GroupMembers { get; set; }
        public ICollection<GroupPost> GroupPosts { get; set; }
    }
} 