using SmokingCessation.Domain.Base;

namespace SmokingCessation.Domain.Entities
{
	public class Group : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int TotalMembers { get; set; } = 0;
        public bool IsPublic { get; set; }
        public Guid CreateBy { get; set; }

        public User Creator { get; set; }
        public ICollection<GroupMember> GroupMembers { get; set; }
        public ICollection<GroupPost> GroupPosts { get; set; }
    }
} 