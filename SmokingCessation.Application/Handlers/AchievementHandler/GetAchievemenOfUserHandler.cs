using SmokingCessation.Application.Queries.Achievement;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.Specifications.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.AchievementHandler
{
    public class GetAchievemenOfUserHandler : IRequestHandler<GetAchievemenOfUserQuery,  BaseResponse<BasePaginatedList<UserAchievementsResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAchievemenOfUserHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<BasePaginatedList<UserAchievementsResponse>>> Handle(GetAchievemenOfUserQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<UserAchievement>();
            var query = repo.Entities
                .Include(c => c.Achievement)
                .Where(c => !c.DeletedTime.HasValue && c.UserId == request.UserId);
            // ✳️ Sắp xếp theo tham số "Sort"
            
            var list = await repo.GetPagging(query, request.SpecParams.PageIndex, request.SpecParams.PageSize);
            var result = _mapper.Map<BasePaginatedList<UserAchievementsResponse>>(list);
            return BaseResponse<BasePaginatedList<UserAchievementsResponse>>.OkResponse(result, "Successfullly");
        }
    }
}
