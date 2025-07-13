using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class GetQuitPlanPhraseCurrentHandler : IRequestHandler<GetQuitPlanPhraseCurrentQuery, List<QuitPlanPhraseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContext;
        public GetQuitPlanPhraseCurrentHandler(IUserContextService userContext, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _userContext = userContext;
            _mapper = mapper;
        }
        public async Task<List<QuitPlanPhraseResponse>> Handle(GetQuitPlanPhraseCurrentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userCurrent = _userContext.GetUserId();
                var timeCurrent = DateTime.Now.Date;
                var listDb = await _unitOfWork.GetRepository<QuitPlanPhrase>()
                                        .Entities
                                        .Where(_ => _.QuitPlan.UserId == userCurrent
                                                 && _.StartDate.Date <= timeCurrent
                                                 && _.EndDate.Date >= timeCurrent)
                                        .ToListAsync();
                return _mapper.Map<List<QuitPlanPhraseResponse>>(listDb);
            }
            catch
            {
                throw;
            }
        }
    }
}
