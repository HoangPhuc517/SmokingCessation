using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SmokingCessation.Presentation.Controllers.Base
{
	[Route("api/[controller]")]
	[ApiController]
	[Produces("application/json")]
	public abstract class ApiControllerBase : ControllerBase
	{
		private ISender _mediator = null!;
		protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

		protected IActionResult Success(object? data = null, string? message = null)
		{
			return Ok(new { success = true, message, data });
		}

		protected IActionResult Error(string message, int statusCode = 400)
		{
			return StatusCode(statusCode, new { success = false, message });
		}
	}
}
