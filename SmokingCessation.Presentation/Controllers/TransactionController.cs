using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Queries.TransactionQuery;
using SmokingCessation.Domain.DTOs.TransactionDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/transaction")]
	[ApiController]
	public class TransactionController(ISender sender) : ControllerBase
	{
		[HttpGet]
		[Authorize(Roles = RoleNames.Admin)]
		public async Task<ActionResult<BasePaginatedList<GetAllTransactionDTO>>> GetTransactions([FromQuery] TransactionSpecification specification)
		{
			var query = new GetAllTransactionQuery(specification);
		
			return await sender.Send(query);
		}

	}
}
