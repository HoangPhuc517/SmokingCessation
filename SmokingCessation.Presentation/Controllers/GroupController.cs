using SmokingCessation.Application.Commands.GroupCommand;
using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/group")]
	[ApiController]
	public class GroupController(ISender sender) : ControllerBase
	{

		 [HttpGet]
		public async Task<ActionResult<BasePaginatedList<GetAllGroupDTO>>> GetAllGroups([FromQuery] GroupSpecifications specifications)
		{
			var query = new GetAllGroupsQuery(specifications);

			return await sender.Send(query);
		}

		[HttpGet]
		[Route("joined")]
		public async Task<ActionResult<BasePaginatedList<GetAllGroupDTO>>> GetAllJoinedGroups([FromQuery] GroupSpecifications specifications)
		{
			var query = new GetJoinedGroupsQuery(specifications);

			return await sender.Send(query);
		}

		[HttpGet]
		[Route("created")]
		public async Task<ActionResult<BasePaginatedList<GetAllGroupDTO>>> GetAllCreatedGroups([FromQuery] GroupSpecifications specifications)
		{
			var query = new GetCreatedGroupsQuery(specifications);

			return await sender.Send(query);
		}

		[HttpGet]
		[Route("{id}")]
		public async Task<ActionResult<GetGroupByIdDTO>> GetGroupById(Guid id)
		{
			var query = new GetGroupByIdQuery(id);

			return await sender.Send(query);
		}

		[HttpPut]
		[Route("{id}")]
		public async Task UpdateGroup(Guid id, UpdateGroupDTO updateDTO)
		{
			var command = new UpdateGroupCommand(id, updateDTO);
			await sender.Send(command);
		}

		[HttpPost]
		[Route("create")]
		public async Task<ActionResult<string>> CreateGroup(CreateGroupDTO createGroup)
		{
			var command = new CreateGroupCommand(createGroup);
			return await sender.Send(command);
		}

	}
}
