using SmokingCessation.Application.Commands.SubscriptionCommand;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/subscription")]
	[ApiController]
	public class SubscriptionController(ISender sender) : ControllerBase
	{
		[HttpPost("create/{memberplanId}")]
		[Authorize]
		public async Task<ActionResult<BaseResponse<string>>> CreateSubscription([FromRoute] Guid memberplanId)
		{
			var command = new CreateSubscriptionCommand(memberplanId);

			return await sender.Send(command);
		}
	}
}
