using SmokingCessation.Application.Queries.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.Account
{
    public class GetNumberShipNameHandler : IRequestHandler<GetNumberShipNameQuery, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public GetNumberShipNameHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(GetNumberShipNameQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                var user = _unitOfWork.GetRepository<User>()
                                      .Entities
                                      .FirstOrDefault(u => u.Id == userId);
                if (user == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                if (string.IsNullOrEmpty(user.MemberShipName))
                {
                    throw new BaseException(StatusCodes.Status404NotFound, "Membership name is null!");
                }
                return user.MemberShipName;
            }
            catch
            {
                throw;
            }
        }
    }
}
