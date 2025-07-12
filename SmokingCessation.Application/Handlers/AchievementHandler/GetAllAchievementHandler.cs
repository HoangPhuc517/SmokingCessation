using SmokingCessation.Application.Queries.Achievement;
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.AchievementHandler
{
    public class GetAllAchievementHandler : IRequestHandler<GetAllAchievementQuery, BasePaginatedList<AchievementsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMapper _mapper;
        public GetAllAchievementHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<AchievementsResponse>> Handle(GetAllAchievementQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<Achievement>();
            var query = repo.Entities
                .Where(c => !c.DeletedTime.HasValue);
            // ✳️ Sắp xếp theo tham số "Sort"
            if (!string.IsNullOrWhiteSpace(request.SpecParams.Sort))
            {
                switch (request.SpecParams.Sort.ToLower())
                {
                    case "pointasc":
                        query = query.OrderBy(f => f.Points);
                        break;
                    case "pointdesc":
                        query = query.OrderByDescending(f => f.Points);
                        break;
                    default:
                        query = query.OrderByDescending(f => f.Description);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(f => f.CreatedTime);
            }
            var list = await repo.GetPagging(query, request.SpecParams.PageIndex, request.SpecParams.PageSize);
            var result = _mapper.Map<BasePaginatedList<AchievementsResponse>>(list);
            return result;
        }
    }
}
