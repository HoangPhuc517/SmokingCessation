using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class GetQuitPlanByIdHandler : IRequestHandler<GetQuitPlanByIdQuery, QuitPlanDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public GetQuitPlanByIdHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper ;
            _unitOfWork = unitOfWork ;
        }
        public async Task<QuitPlanDetailResponse> Handle(GetQuitPlanByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var quitPlan = await _unitOfWork.GetRepository<QuitPlan>()
                                          .Entities
                                          .Include(x => x.QuitPlanPhrases
                                                         .Where(y => !y.DeletedTime.HasValue))
                                          .FirstOrDefaultAsync(x => x.Id == request.Id);

                if (quitPlan == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                return _mapper.Map<QuitPlanDetailResponse>(quitPlan);
            }
            catch
            {
                throw;
            }
        }
    }
}
