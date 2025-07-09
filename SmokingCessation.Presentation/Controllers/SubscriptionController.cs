using SmokingCessation.Application.Commands.SubscriptionCommand;
using SmokingCessation.Application.Queries.SubscriptionQuery;
using SmokingCessation.Domain.DTOs.SubscriptionDTO;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/subscription")]
	[ApiController]
	public class SubscriptionController(ISender sender) : ControllerBase
	{
		[HttpPost("create/{memberplanId}")]
		[Authorize(Roles = RoleNames.Member)]
		public async Task<ActionResult<BaseResponse<string>>> CreateSubscription([FromRoute] Guid memberplanId)
		{
			var command = new CreateSubscriptionCommand(memberplanId);

			return await sender.Send(command);
		}

		[HttpGet]
		[Authorize(Roles = RoleNames.Member)]
		public async Task<ActionResult<BasePaginatedList<GetSubscriptionDTO>>> GetListSubscriptions(int PageSize = 1, int PageNumber = 10)
		{
			var command = new GetOwnSubscriptionQuery(PageSize, PageNumber);

			return await sender.Send(command);
		}

	}
}
