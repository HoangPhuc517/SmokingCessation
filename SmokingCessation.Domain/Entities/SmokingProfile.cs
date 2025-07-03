using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class SmokingProfile : BaseEntity
    {
        public int CigarettesPerDay { get; set; }
        public decimal CigarettePrice { get; set; }
        public int CigarettesPerPack { get; set; }
        public int SmokingYears { get; set; }
        public string? Nicotine { get; set; }
        public string SmokingTriggers { get; set; }
        public int QuitAttempts { get; set; }
        public string? HealthConcerns { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
    }
} 