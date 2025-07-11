using SmokingCessation.Application.Queries.Dashboard;
using SmokingCessation.Domain.DTOs.DashboardDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/dashboard")]
	[ApiController]
	public class DashboardController(ISender sender) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<DashboardResponseDTO>> GetGeneralDashboard()
		
		{
			var query = new GeneralDashboardQuery();
			return await sender.Send(query);
		}
	}
} 