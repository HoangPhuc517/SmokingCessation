using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Queries;
using SmokingCessation.Domain.Specifications;
using SmokingCessation.Presentation.Controllers.Base;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/user")]
	[ApiController]
	public class UserController(ISender sender) : ApiControllerBase
	{
		[HttpGet]
		public async Task<IActionResult> GetAllUser([FromQuery] UserSpecifications userSpecParams)
		{
			var query = new GetAllUsersQuery(userSpecParams);

			var result = await sender.Send(query);
			return Ok(result);
		}
	}
}
