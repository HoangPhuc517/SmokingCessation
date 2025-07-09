using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Achievement
{
    public class GetAllAchievementQuery : IRequest<BasePaginatedList<BlogResponse>>
    {
        public AchievementSpecification AchieveSpecifications { get; set; }
        public GetAllAchievementQuery(AchievementSpecification achieveSpecifications)
        {
            this.AchieveSpecifications = achieveSpecifications ?? throw new ArgumentNullException(nameof(achieveSpecifications));
        }
    }
}
