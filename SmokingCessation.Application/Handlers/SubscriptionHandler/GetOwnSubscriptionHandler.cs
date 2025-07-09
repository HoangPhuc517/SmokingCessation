using SmokingCessation.Application.Queries.SubscriptionQuery;
using SmokingCessation.Domain.DTOs.SubscriptionDTO;

namespace SmokingCessation.Application.Handlers.SubscriptionHandler
{
	public class GetOwnSubscriptionHandler : IRequestHandler<GetOwnSubscriptionQuery, BasePaginatedList<GetSubscriptionDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContext;

		public GetOwnSubscriptionHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContext)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContext = userContext;
		}

		public async Task<BasePaginatedList<GetSubscriptionDTO>> Handle(GetOwnSubscriptionQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContext.GetUserId();

			var query = _unitOfWork.GetRepository<Subscription>()
				.Entities.Where(x => x.UserId == userId).Include(x => x.Plan)
				.OrderByDescending(x => x.CreatedTime);

			var result = await _unitOfWork.GetRepository<Subscription>().GetPagging(query, request.PageNumber, request.PageSize);

			return _mapper.Map<BasePaginatedList<GetSubscriptionDTO>>(result);
		}
	}
}
