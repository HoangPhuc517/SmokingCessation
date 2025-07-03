using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class UserAchievement : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid AchievementId { get; set; }

        public User User { get; set; }
        public Achievement Achievement { get; set; }
    }
} 