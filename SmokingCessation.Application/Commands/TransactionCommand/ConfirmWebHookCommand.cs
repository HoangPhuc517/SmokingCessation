using SmokingCessation.Domain.DTOs.PayOsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.TransactionCommand
{
	public class ConfirmWebHookCommand : IRequest<string>
	{
		public WebhookURL webhookURL { get; set; }

		public ConfirmWebHookCommand(WebhookURL webhookURL)
		{
			this.webhookURL = webhookURL;
		}
	}
}
