using SmokingCessation.Application.Commands.GroupMemberCommand;
using SmokingCessation.Application.Commands.GroupPostCommand;
using SmokingCessation.Application.Queries.GroupMemberQuery;
using SmokingCessation.Domain.DTOs.GroupMemberDTO;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/group-member")]
	[ApiController]
	public class GroupMemberController(ISender sender) : ControllerBase
	{

		/// <summary>
		/// Join a group by its ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpPost]
		[Route("join-group")]
		public async Task<ActionResult<string>> JoinGroup(Guid id)
		{
			var command = new CreateGroupMemberCommand(id);
			return await sender.Send(command);
		}


		[HttpGet]
		[Route("get-members/{groupId}")]
		public async Task<ActionResult<BasePaginatedList<GetAllMembersDTO>>> GetGroupMembers(Guid groupId, [FromQuery] MemberSpecifications specifications)
		{
			var query = new GetAllMemberQuery(groupId, specifications);
			return await sender.Send(query);
		}
	}
}
