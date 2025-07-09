using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.TransactionCommand
{
	public class CreateTransactionCommand : IRequest<string>
	{
		public Guid SubscriptionId { get; set; }

		public CreateTransactionCommand(Guid subscriptionId)
		{
			SubscriptionId = subscriptionId;
		}
	}
}
