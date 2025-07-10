using SmokingCessation.Application.Commands.QuitPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class DeteleQuitPlanHandler : IRequestHandler<DeleteQuitPlanCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public DeteleQuitPlanHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(DeleteQuitPlanCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var userId = _userContextService.GetUserId();
                var quitPlan = await _unitOfWork.GetRepository<QuitPlan>()
                                          .Entities
                                          .Include(x => x.QuitPlanPhrases)
                                          .FirstOrDefaultAsync(x => x.Id == request.QuitPlanId && x.UserId == userId);
                if (quitPlan is null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound + " " + ErrorMessages.ErrorMessageUnauthorized);
                if (quitPlan.QuitPlanPhrases.Any())
                {
                    foreach (var phrase in quitPlan.QuitPlanPhrases)
                    {
                        phrase.UpdateIsDeleted(true, userId.ToString());
                        await _unitOfWork.GetRepository<QuitPlanPhrase>().UpdateAsync(phrase);
                    }
                }
                quitPlan.UpdateIsDeleted(true, userId.ToString());
                await _unitOfWork.GetRepository<QuitPlan>().UpdateAsync(quitPlan);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return SuccessMessages.SuccessMessageObjectDeleted;
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
