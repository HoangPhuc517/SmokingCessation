using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class ChatBox : BaseEntity
    {
        public string Status { get; set; }
        public Guid UserId { get; set; }
        public Guid CoachId { get; set; }

        public User User { get; set; }
        public User Coach { get; set; }
        public ICollection<Message> Messages { get; set; }
    }
} 