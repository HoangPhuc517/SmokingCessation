using SmokingCessation.Application.Queries.DailyProgress;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.DailyProgressHandler
{
    public class GetDailyProgressOfUserHandler : IRequestHandler<GetDailyProgressOfUserQuery, BaseResponse<BasePaginatedList<DailyProgressResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMapper _mapper;
        public GetDailyProgressOfUserHandler(IUnitOfWork unitOfWork, IMapper mapper) 
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<BasePaginatedList<DailyProgressResponse>>> Handle(GetDailyProgressOfUserQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<DailyProgress>();
            var query = repo.Entities
                .Include(c => c.User)
                .Where(c => c.UserId == request.UserId);
            if (!query.Any()) return BaseResponse<BasePaginatedList<DailyProgressResponse>>.OkResponse("User has no daily progress yet");
            // ✳️ Sắp xếp theo tham số "Sort"
            if (!string.IsNullOrWhiteSpace(request.BaseSpecification.Sort))
            {
                switch (request.BaseSpecification.Sort.ToLower())
                {
                    case "startdateasc":
                        query = query.OrderBy(f => f.StartDate);
                        break;
                    case "startdatedesc":
                        query = query.OrderByDescending(f => f.StartDate);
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
            var list = await repo.GetPagging(query, request.BaseSpecification.PageIndex, request.BaseSpecification.PageSize);
            var result = _mapper.Map<BasePaginatedList<DailyProgressResponse>>(list);
            return 
             BaseResponse<BasePaginatedList<DailyProgressResponse>>.OkResponse(result, "Get Successfully");
        }
    }
}
