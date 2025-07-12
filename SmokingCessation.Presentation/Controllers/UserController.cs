
using AutoMapper.Execution;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/user")]
	[ApiController]
	public class UserController(ISender sender) : ApiControllerBase
	{

		
		[HttpGet]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<IActionResult> GetAllUser([FromQuery] UserSpecifications userSpecParams)
		{
			var query = new GetAllUsersQuery(userSpecParams);

			var result = await sender.Send(query);
			return Ok(result);
		}


		
		[HttpGet]
		[Route("get-coaches")]
		public async Task<ActionResult<BasePaginatedList<GetCoachDTO>>> GetAllCoaches(string? SearchTerm, int PageSize = 1, int PageNumber = 10)
		{
			var command = new GetAllCoachQuery(SearchTerm, PageNumber, PageSize);

			return await sender.Send(command);
		}


		[HttpGet]
		[Authorize(Roles = RoleNames.MemberOrAdmin)]
		[Route("get-coach/{coachId}")]
		public async Task<ActionResult<GetCoachByIdDTO>> GetCoachById(Guid coachId)
		{
			var command = new GetCoachByIdQuery(coachId);

			return await sender.Send(command);
		}


		[HttpPut]
		[Route("update-profile")]
		public async Task<ActionResult<UpdateResponseDTO>> UpdateProfile([FromForm] UpdateProfileDTO request)
		{
			var command = new UpdateProfileCommand(request);

			return await sender.Send(command);
		}


		[HttpGet]
		[Route("get-profile")]
		public async Task<IActionResult> GetUserProfile(Guid? userId)
		{
			var query = new GetUserProfileQuery(userId);

			var result = await sender.Send(query);
			return Ok(result);
		}
	}
}