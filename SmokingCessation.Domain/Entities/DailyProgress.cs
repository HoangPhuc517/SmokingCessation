using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class DailyProgress : BaseEntity
    {
        public int CigarettesSmoked { get; set; }
        public string? HealthStatus { get; set; }
        public decimal MoneySaved { get; set; }
        public int MoodRating { get; set; }
        public int CravingRating { get; set; }
        public string? Triggers { get; set; }
        public DateTime StartDate { get; set; }
        public string? Note { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
    }
} 