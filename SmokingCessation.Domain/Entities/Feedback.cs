using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class Feedback : BaseEntity
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public Guid UserId { get; set; }
        public Guid CoachId { get; set; }

        public User User { get; set; }
        public User Coach { get; set; }
    }
} 