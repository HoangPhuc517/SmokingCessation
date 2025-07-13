
using AutoMapper.Execution;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/user")]
	[ApiController]
	public class UserController(ISender sender) : ApiControllerBase
	{

		/// <summary>
		/// Admin lấy ds người dùng.
		/// </summary>
		[HttpGet]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<IActionResult> GetAllUser([FromQuery] UserSpecifications userSpecParams)
		{
			var query = new GetAllUsersQuery(userSpecParams);

			var result = await sender.Send(query);
			return Ok(result);
		}


		/// <summary>
		/// Danh sách coach.
		/// </summary>
		[HttpGet]
		[Route("get-coaches")]
		public async Task<ActionResult<BasePaginatedList<GetCoachDTO>>> GetAllCoaches(string? SearchTerm, int PageSize = 1, int PageNumber = 10)
		{
			var command = new GetAllCoachQuery(SearchTerm, PageNumber, PageSize);

			return await sender.Send(command);
		}

		/// <summary>
		/// Lấy coach profile. (Author (Admin, Member))
		/// </summary>
		[HttpGet]
		//[Authorize(Roles = RoleNames.MemberOrAdmin)]
		[Route("get-coach/{coachId}")]
		public async Task<ActionResult<GetCoachByIdDTO>> GetCoachById(Guid coachId)
		{
			var command = new GetCoachByIdQuery(coachId);

			return await sender.Send(command);
		}

		/// <summary>
		/// User Update Profile.
		/// </summary>
		[HttpPut]
		[Route("update-profile")]
		public async Task<ActionResult<UpdateResponseDTO>> UpdateProfile([FromForm] UpdateProfileDTO request)
		{
			var command = new UpdateProfileCommand(request);

			return await sender.Send(command);
		}

		/// <summary>
		/// Thông tin user
		/// </summary>
		/// <param name="userId">
		/// - Get Own Profile: userId = null
		/// - Get Profile By Id: userId = Guid
		/// </param>
		/// <returns>Trả về token nếu đăng nhập thành công</returns>
		[HttpGet]
		[Route("get-profile")]
		public async Task<IActionResult> GetUserProfile(Guid? userId)
		{
			var query = new GetUserProfileQuery(userId);

			var result = await sender.Send(query);
			return Ok(result);
		}

		[HttpGet("numbership-name")]
        public async Task<ActionResult<UserCustomTamDTO>> GetNumberShipName()
        {
            var query = new GetNumberShipNameQuery();
            var result = await sender.Send(query);
            return Ok(result);
        }
    }
}