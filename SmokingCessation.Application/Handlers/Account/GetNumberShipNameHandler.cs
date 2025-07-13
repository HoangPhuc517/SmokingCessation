using SmokingCessation.Application.Queries.Account;
using SmokingCessation.Domain.DTOs.AccountDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.Account
{
    public class GetNumberShipNameHandler : IRequestHandler<GetNumberShipNameQuery, UserCustomTamDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public GetNumberShipNameHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<UserCustomTamDTO> Handle(GetNumberShipNameQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                var user = await _unitOfWork.GetRepository<User>()
                                      .Entities
                                      .FirstOrDefaultAsync(_ => _.Id == userId, cancellationToken);
                if (user == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                return new UserCustomTamDTO
                {
                    MemberShipName = user.MemberShipName,
                    SurveyCompleted = user.SurveyCompleted
                };
            }
            catch
            {
                throw;
            }
        }
    }
}
