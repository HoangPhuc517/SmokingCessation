using SmokingCessation.Application.Commands.QuitPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class CreateQuitPlanHandler : IRequestHandler<CreateQuitPlanCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public CreateQuitPlanHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(CreateQuitPlanCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var quitPlan = _mapper.Map<QuitPlan>(request.CreateQuitPlanceRequest);
                quitPlan.UserId = _userContextService.GetUserId();
                await _unitOfWork.GetRepository<QuitPlan>().InsertAsync(quitPlan);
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
