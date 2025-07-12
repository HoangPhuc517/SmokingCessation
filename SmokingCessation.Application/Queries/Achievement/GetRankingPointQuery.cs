using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.Specifications.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Achievement
{
    public class GetRankingPointQuery : IRequest<BasePaginatedList<RankingDto>>
    {
        public BaseSpecification Params { get; set; }
        public GetRankingPointQuery(BaseSpecification param) 
        {
            Params = param ?? throw new ArgumentNullException(nameof(param));
        }
    }
}
