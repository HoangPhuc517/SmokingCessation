using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class GetAllQuitPlanPhraseHandler : IRequestHandler<GetAllQuitPlanPhraseQuery, BasePaginatedList<QuitPlanPhraseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public GetAllQuitPlanPhraseHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<BasePaginatedList<QuitPlanPhraseResponse>> Handle(GetAllQuitPlanPhraseQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.GetRepository<QuitPlanPhrase>()
                    .Entities
                    .Where(x => x.QuitPlanId == request.Id && !x.DeletedTime.HasValue)
                    .OrderBy(x => x.PhaseNumber);
                var paginatedList = await _unitOfWork.GetRepository<QuitPlanPhrase>()
                                                .GetPagging
                                                (
                                                     query,
                                                     request.Paging.PageIndex,
                                                     request.Paging.PageSize
                                                );
                return _mapper.Map<BasePaginatedList<QuitPlanPhraseResponse>>(paginatedList);
            }
            catch
            {
                throw;
            }
        }
    }
}
