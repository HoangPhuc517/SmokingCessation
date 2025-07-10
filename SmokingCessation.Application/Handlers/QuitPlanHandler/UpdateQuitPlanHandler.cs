using SmokingCessation.Application.Commands.QuitPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class UpdateQuitPlanHandler : IRequestHandler<UpdateQuitplanCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public UpdateQuitPlanHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(UpdateQuitplanCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var quitPlan = _unitOfWork.GetRepository<QuitPlan>().GetById(request.UpdateQuitPlanceRequest.Id);

                if (quitPlan is null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                _mapper.Map(request.UpdateQuitPlanceRequest, quitPlan);
                quitPlan.UpdateModifiedProperties(null, _userContextService.GetUserId().ToString());

                await _unitOfWork.GetRepository<QuitPlan>().UpdateAsync(quitPlan);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return quitPlan.Id.ToString();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
