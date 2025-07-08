using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Net.payOS.Types;
using SmokingCessation.Application.Commands.TransactionCommand;
using SmokingCessation.Domain.DTOs.PayOsDTO;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PayOsController(ISender sender) : ControllerBase
	{
		[HttpPost("create-link/{subscriptionId}")]
		[Authorize]
		public async Task<ActionResult<string>> CreatePaymentLink([FromRoute] Guid subscriptionId)
		{
			var command = new CreateTransactionCommand(subscriptionId);
			
			return await sender.Send(command);
		}

		[HttpPost("confirm-webhook")]
		public async Task<ActionResult<string>> ConfirmWebhook(WebhookURL body)
		{
			if (body == null || string.IsNullOrEmpty(body.webhook_url))
			{
				return BadRequest("Invalid webhook URL.");
			}

			var command = new ConfirmWebHookCommand(body);
			return await sender.Send(command);
		}

		[HttpPost("webhook")]
		public async Task HandleWebhook([FromBody] WebhookType webhookData)
		{
			var command = new HandleWebhookCommand(webhookData);

			await sender.Send(command);
		}
	}
}
