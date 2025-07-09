
using Net.payOS.Types;

namespace SmokingCessation.Application.Commands.TransactionCommand
{
	public class HandleWebhookCommand : IRequest<Unit>
	{
		public WebhookType webhookType { get; set; }
		public HandleWebhookCommand(WebhookType webhookData)
		{
			this.webhookType = webhookData;
		}
	}
}
