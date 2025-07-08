using SmokingCessation.Application.Commands.TransactionCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.TransactionHandler
{
	public class ConfirmWebHookHandler(IPayOSService _payOSService) : IRequestHandler<ConfirmWebHookCommand, string>
	{
		public async Task<string> Handle(ConfirmWebHookCommand request, CancellationToken cancellationToken)
		{
			return await _payOSService.ConfirmWebhook(request.webhookURL);
		}
	}
}
