using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class GetAllQuitPlanByUserCurrentHandler : IRequestHandler<GetAllQuitPlanByUserCurrentQuery, BasePaginatedList<QuitPlanResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public GetAllQuitPlanByUserCurrentHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<BasePaginatedList<QuitPlanResponse>> Handle(GetAllQuitPlanByUserCurrentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                var query = _unitOfWork.GetRepository<QuitPlan>()
                    .Entities
                    .Include(x => x.QuitPlanPhrases.Where( _ => !_.DeletedTime.HasValue))
                    .Where(x => x.UserId == userId && !x.DeletedTime.HasValue)
                    .OrderByDescending(x => x.CreatedTime)
                    .AsSplitQuery();

                var paginatedList = await _unitOfWork.GetRepository<QuitPlan>()
                                               .GetPagging
                                               (
                                                    query, 
                                                    request.Paging.PageIndex, 
                                                    request.Paging.PageSize
                                                );
                return _mapper.Map<BasePaginatedList<QuitPlanResponse>>(paginatedList);
            }
            catch
            {
                throw;
            }
        }
    }
}
