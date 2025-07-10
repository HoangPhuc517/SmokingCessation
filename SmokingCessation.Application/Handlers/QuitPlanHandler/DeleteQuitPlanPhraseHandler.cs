using SmokingCessation.Application.Commands.QuitPlan;
using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class DeleteQuitPlanPhraseHandler : IRequestHandler<DeleteQuitPlanPhraseCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public DeleteQuitPlanPhraseHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(DeleteQuitPlanPhraseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var quitPlanPhrase = _unitOfWork.GetRepository<QuitPlanPhrase>()
                                                .Entities
                                                .Include(q => q.QuitPlan)
                                                .FirstOrDefault(q => q.Id == request.Id && q.QuitPlan.UserId == _userContextService.GetUserId());

                if (quitPlanPhrase is null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound + " " + ErrorMessages.ErrorMessageUnauthorized);

                quitPlanPhrase.UpdateIsDeleted(true, _userContextService.GetUserId().ToString());

                await _unitOfWork.GetRepository<QuitPlanPhrase>().UpdateAsync(quitPlanPhrase);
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
