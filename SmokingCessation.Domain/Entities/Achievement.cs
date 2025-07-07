using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class Achievement : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string Criteria { get; set; }
        public string Type { get; set; }
        public int Points { get; set; }

        public ICollection<UserAchievement> UserAchievements { get; set; }
    }
} 