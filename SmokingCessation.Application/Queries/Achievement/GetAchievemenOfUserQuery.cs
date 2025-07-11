using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.Specifications.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Achievement
{
    public class GetAchievemenOfUserQuery : IRequest<BaseResponse<BasePaginatedList<UserAchievementsResponse>>>
    {
        public BaseSpecification SpecParams { get; set; }
        public Guid UserId { get; set; }
        public GetAchievemenOfUserQuery(BaseSpecification Specifications, Guid userId)
        {
            this.SpecParams = Specifications ?? throw new ArgumentNullException(nameof(Specifications));
            UserId = userId;
        }
    }
}
