using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.AchievementsDTO
{
    public class AchievementsResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string Criteria { get; set; }
        public string Type { get; set; }
        public int Points { get; set; }
    }
    public class RankingDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string AvatarUrl { get; set; }
        public int TotalPoint { get; set; }
    }
    public class UserAchievementsResponse
    {
        public Guid UserId { get; set; }
        public Guid AchievementId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string Type { get; set; }
        public int Points { get; set; }
    }

}
