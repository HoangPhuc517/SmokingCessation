using SmokingCessation.Application.Queries.Achievement;
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.Interfaces.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.AchievementHandler
{
    public class GetRankingPointHandler : IRequestHandler<GetRankingPointQuery, BasePaginatedList<RankingDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMapper _mapper;
        public GetRankingPointHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<RankingDto>> Handle(GetRankingPointQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<User>();
            var query = repo.Entities
                .Where(c => !c.DeletedTime.HasValue);
            if (!string.IsNullOrWhiteSpace(request.Params.Sort))
            {
                switch (request.Params.Sort.ToLower())
                {
                    case "pointasc":
                        query = query.OrderBy(f => f.TotalPoint);
                        break;
                    case "pointdesc":
                        query = query.OrderByDescending(f => f.TotalPoint);
                        break;
                    default:
                        query = query.OrderByDescending(f => f.CreatedTime);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(f => f.CreatedTime);
            }
            var list = await repo.GetPagging(query, request.Params.PageIndex, request.Params.PageSize);
            var result = _mapper.Map<BasePaginatedList<RankingDto>>(list);
            return result;
        }
    }
}
