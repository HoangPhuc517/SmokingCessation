using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Queries.MemberShipPlanQuery;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/membershipplan")]
	[ApiController]
	public class MemberShipPlanController(ISender sender) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<List<GetMembershipPlanDTO>>> GetMemberShipPlanPlans()
		{
			var query = new GetMemberShipPlanQuery();
			 
			return await sender.Send(query);
		}
	}
}
