using SmokingCessation.Application.Commands.GroupCommand;
using SmokingCessation.Application.Commands.GroupCommentCommand;
using SmokingCessation.Application.Queries.GroupCommentQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.DTOs.PostCommentDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/group-comment")]
	[ApiController]
	public class GroupCommentController(ISender sender) : ControllerBase
	{
		[HttpGet]
		[Route("by-post/{id}")]
		public async Task<ActionResult<BasePaginatedList<GroupCommentDTO>>> GetCommentByPost(Guid id, [FromQuery] GroupCommentSpecification specification)
		{
			var query = new GetCommentByPostIdQuery(id, specification);

			return await sender.Send(query);
		}

		[HttpPost]
		[Route("create")]
		public async Task<ActionResult<string>> CreateComment([FromBody] CreateGroupCommentCommand command)
		{
			return await sender.Send(command);
		}
	}
}
