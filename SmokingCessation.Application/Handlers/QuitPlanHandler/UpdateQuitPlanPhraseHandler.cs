using SmokingCessation.Application.Commands.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class UpdateQuitPlanPhraseHandler : IRequestHandler<UpdateQuitPlanPhraseCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public UpdateQuitPlanPhraseHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(UpdateQuitPlanPhraseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var quitPlancePhrase = _unitOfWork.GetRepository<QuitPlanPhrase>().GetById(request.UpdateQuitPlancePhraseRequest.Id);

                if (quitPlancePhrase is null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                _mapper.Map(request.UpdateQuitPlancePhraseRequest, quitPlancePhrase);
                quitPlancePhrase.UpdateModifiedProperties(null, _userContextService.GetUserId().ToString());

                await _unitOfWork.GetRepository<QuitPlanPhrase>().UpdateAsync(quitPlancePhrase);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return quitPlancePhrase.Id.ToString();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
