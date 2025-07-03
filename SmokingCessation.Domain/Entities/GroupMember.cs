using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class GroupMember : BaseEntity
    {
        public string Role { get; set; }
        public Guid UserId { get; set; }
        public Guid GroupId { get; set; }

        public User User { get; set; }
        public Group Group { get; set; }
    }
} 