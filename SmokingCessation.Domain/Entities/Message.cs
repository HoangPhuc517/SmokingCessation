using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class Message : BaseEntity
    {
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public Guid ChatBoxId { get; set; }
        public Guid SenderId { get; set; }

        public ChatBox ChatBox { get; set; }
        public User Sender { get; set; }
    }
} 