using SmokingCessation.Application.Queries.MemberShipPlanQuery;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.MemberShipPlanHandler
{
	public class GetMemberShipPlanHandler(IUnitOfWork _unitOfWork, IMapper _mapper) : IRequestHandler<GetMemberShipPlanQuery, List<GetMembershipPlanDTO>>
	{

		public async Task<List<GetMembershipPlanDTO>> Handle(GetMemberShipPlanQuery request, CancellationToken cancellationToken)
		{
			var result = await _unitOfWork.GetRepository<MembershipPlan>().GetAllAsync();
			if (result == null || !result.Any())
			{
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
			}

			return _mapper.Map<List<GetMembershipPlanDTO>>(result.ToList());
		}
	}
}
