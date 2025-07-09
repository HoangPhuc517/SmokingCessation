using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.AchievementsDTO
{
    public class AchievementsResponse
    {

    }
    public class RankingDto
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string AvatarUrl { get; set; }
        public int TotalPoints { get; set; }
    }

}
