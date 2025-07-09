using SmokingCessation.Application.Commands.SubscriptionCommand;

namespace SmokingCessation.Application.Handlers.SubscriptionHandler
{
	public class CreateSubscriptionHandler : IRequestHandler<CreateSubscriptionCommand, BaseResponse<string>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContext;
		public CreateSubscriptionHandler(IUnitOfWork unitOfWork, IUserContextService userContext)
		{
			_unitOfWork = unitOfWork;
			_userContext = userContext; 
		}
		public async Task<BaseResponse<string>> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
		{
			try
			{
				var userId = _userContext.GetUserId();
				
				var memberplan = await _unitOfWork.GetRepository<MembershipPlan>()
					.FirstOrDefaultAsync(_ => _.Id == request.MemberShipPlanId);

				var subscription = new Subscription
				{
					UserId = userId,
					PlanId = request.MemberShipPlanId,
					StartDate = DateTime.UtcNow,
					EndDate = DateTime.UtcNow.AddDays(memberplan.DurationInDays),
					Amount = memberplan.Price,
					AutoRenewal = false,
					IsActive = false
				};

				await _unitOfWork.GetRepository<Subscription>().InsertAsync(subscription);
				await _unitOfWork.SaveAsync();

				return new BaseResponse<string>
				{
					Code = StatusCodes.Status201Created,
					Message = "Subscription created successfully",
					StatusCode = HttpStatusCode.Created,
				};

			}catch(Exception ex)
			{
				throw new BaseException(StatusCodes.Status500InternalServerError, ex.Message);
			}
		}
	}
}
