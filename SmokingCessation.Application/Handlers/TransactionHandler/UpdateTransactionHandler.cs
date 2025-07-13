using Net.payOS.Types;
using SmokingCessation.Application.Commands.TransactionCommand;
using SmokingCessation.Domain.Enums;
using System.Globalization;
using Transaction = SmokingCessation.Domain.Entities.Transaction;

namespace SmokingCessation.Application.Handlers.TransactionHandler
{
	public class UpdateTransactionHandler : IRequestHandler<HandleWebhookCommand, Unit>
	{

		private readonly IUnitOfWork _unitOfWork;
		private readonly IPayOSService _payOSService;

		public UpdateTransactionHandler(IUnitOfWork unitOfWork, IPayOSService payOSService)
		{
			_unitOfWork = unitOfWork;
			_payOSService = payOSService;
		}

		public async Task<Unit> Handle(HandleWebhookCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				WebhookData data = _payOSService.HandlePaymentWebhook(request.webhookType);

				var transaction = await _unitOfWork.GetRepository<Transaction>()
					.FirstOrDefaultAsync(x => x.OrderCode == data.orderCode.ToString());

				if (transaction != null)
				{
					transaction.PaidAt = DateTimeOffset.ParseExact(
									data.transactionDateTime,
									"yyyy-MM-dd HH:mm:ss",
									CultureInfo.InvariantCulture).UtcDateTime;
					transaction.ReturnCode = data.code;
					transaction.ReturnMessage = data.desc;
					transaction.Status = data.code != "00" ? PaymentStatus.Failed.ToString() : PaymentStatus.Completed.ToString();

					if (data.code == "00")
					{

						var subscription = await _unitOfWork.GetRepository<Subscription>()
						.FindByAndInclude(s => s.Id == transaction.SubscriptionId, s => s.Plan);

						subscription.StartDate = DateTime.UtcNow;
						subscription.EndDate = subscription.StartDate.AddDays(subscription.Plan.DurationInDays);
						subscription.IsActive = true;

						var user = await _unitOfWork.GetRepository<User>()
							.FirstOrDefaultAsync(u => u.Id == subscription.UserId);

						user.AvailablePlan = subscription.Plan.DurationInDays;
						user.MemberShipName = subscription.Plan.Name;

						await _unitOfWork.GetRepository<Subscription>().UpdateAsync(subscription);
						await _unitOfWork.GetRepository<User>().UpdateAsync(user);
					}

					await _unitOfWork.GetRepository<Transaction>().UpdateAsync(transaction);
					await _unitOfWork.SaveAsync();
				}

				_unitOfWork.CommitTransaction();
				return Unit.Value;

			}
			catch (Exception e)
			{
				_unitOfWork.RollBack();
				throw e;
			}
		}
	}
}
