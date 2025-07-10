using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.GroupCommand;
using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/grouppost")]
	[ApiController]
	public class GroupPostController(ISender sender) : ControllerBase
	{

		[HttpGet]
		public async Task<ActionResult<BasePaginatedList<GetAllGroupPostDTO>>> GetAllGroupPosts([FromQuery] GroupPostSpecifications specifications)
		{
			var query = new GetAllGroupPostsQuery(specifications);

			return await sender.Send(query);
		}

		//[HttpGet]
		//[Route("{id}")]
		//public async Task<ActionResult<GetGroupPostByIdDTO>> GetGroupPostById(Guid id)
		//{
		//	var query = new GetGroupPostByIdQuery(id);

		//	return await sender.Send(query);
		//}

		//[HttpPut]
		//[Route("{id}")]
		//public async Task UpdateGroupPost(Guid id, UpdateGroupPostDTO updateDTO)
		//{
		//	var command = new UpdateGroupPostCommand(id, updateDTO);
		//	await sender.Send(command);
		//}

		//[HttpPost]
		//[Route("create")]
		//public async Task<ActionResult<string>> CreateGroup(CreateGroupPostDTO createDTO)
		//{
		//	var command = new CreateGroupPostCommand(createDTO);
		//	return await sender.Send(command);
		//}
	}
}
