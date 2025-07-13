using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.Specifications.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Achievement
{
    public class GetAllAchievementQuery : IRequest<BasePaginatedList<AchievementsResponse>>
    {
        public BaseSpecification SpecParams { get; set; }
        public GetAllAchievementQuery(BaseSpecification Specifications)
        {
            this.SpecParams = Specifications ?? throw new ArgumentNullException(nameof(BaseSpecification));
        }
    }
}
