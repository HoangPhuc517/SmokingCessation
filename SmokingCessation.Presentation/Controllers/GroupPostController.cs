using SmokingCessation.Application.Commands.GroupPostCommand;
using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Domain.DTOs.GroupPostDTO;
using SmokingCessation.Domain.Specifications;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/group-post")]
	[ApiController]
	public class GroupPostController(ISender sender) : ControllerBase
	{
		/// <summary>
		/// Admin get list Post.
		/// </summary>
		[HttpGet]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<ActionResult<BasePaginatedList<GetGroupPostDTO>>> GetAllGroupPosts([FromQuery] GroupPostSpecifications specifications)
		{
			var query = new GetAllGroupPostsQuery(specifications);

			return await sender.Send(query);
		}

		/// <summary>
		/// Lấy post detiail.
		/// </summary>
		[HttpGet]
		[Route("{id}")]
		public async Task<ActionResult<GetGroupPostDTO>> GetGroupPostById(Guid id)
		{
			var query = new GetGroupPostByIdQuery(id);

			return await sender.Send(query);
		}


		/// <summary>
		/// Lấy tất cả post trong group.
		/// </summary>
		[HttpGet]
		[Route("by-group/{groupId}")]
		public async Task<ActionResult<BasePaginatedList<GetPostByGroupIdDTO>>> GetListPostByGroupId(Guid groupId, [FromQuery] GroupPostSpecifications specifications)
		{
			var query = new GetPostByGroupIdQuery(groupId, specifications);

			return await sender.Send(query);
		}

		[HttpGet]
		[Route("own-posts/{groupId}")]
		public async Task<ActionResult<BasePaginatedList<GetOwnPostDTO>>> GetOwnPosts(Guid groupId,[FromQuery] GroupPostSpecifications specifications)
		{
			var query = new GetOwnPostQuery(groupId, specifications);

			return await sender.Send(query);
		}

		/// <summary>
		/// Update post (chỉ author của bài post đó or role Admin mới update được).
		/// </summary>
		[HttpPut]
		[Route("{id}")]
		public async Task<IActionResult> UpdateGroupPost(Guid id, [FromForm] UpdateGroupPostDTO updatedto)
		{
			var command = new UpdateGroupPostCommand(id, updatedto);
			await sender.Send(command);
			return NoContent();
		}


		/// <summary>
		/// Create post (chỉ member trong group đó or role Admin mới create được).
		/// </summary>
		[HttpPost]
		[Route("create")]
		public async Task<ActionResult<string>> CreateGroupPost([FromForm] CreateGroupPostDTO createDTO)
		{
			var command = new CreateGroupPostCommand(createDTO);
			return await sender.Send(command);
		}
	}
}
