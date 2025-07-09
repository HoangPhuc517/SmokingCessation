namespace SmokingCessation.Application.Commands.SubscriptionCommand
{
	public class CreateSubscriptionCommand : IRequest<BaseResponse<string>>
	{
		public Guid MemberShipPlanId { get; set; }
		public CreateSubscriptionCommand(Guid memberShipPlanId)
		{
			MemberShipPlanId = memberShipPlanId;
		}
	}
}
