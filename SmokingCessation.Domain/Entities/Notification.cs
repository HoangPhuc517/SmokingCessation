using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public string? Data { get; set; }
        public int Priority { get; set; }
        public bool IsRead { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
    }
} 