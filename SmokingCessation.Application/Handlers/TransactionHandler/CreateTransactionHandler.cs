using SmokingCessation.Application.Commands.TransactionCommand;
using SmokingCessation.Domain.Enums;


namespace SmokingCessation.Application.Handlers.TransactionHandler
{
	public class CreateTransactionHandler : IRequestHandler<CreateTransactionCommand, string>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContext;
		private readonly IPayOSService _payOSService;

		public CreateTransactionHandler(IUnitOfWork unitOfWork, IUserContextService userContext, IPayOSService payOSService)
		{
			_unitOfWork = unitOfWork;
			_userContext = userContext;
			_payOSService = payOSService;
		}

		public async Task<string> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
		{
				 _unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContext.GetUserId();

				var subscription = await _unitOfWork.GetRepository<Subscription>()
					.FindByAndInclude(x => x.Id == request.SubscriptionId && x.UserId == userId, x => x.Plan);

				if (subscription == null)
				{
					throw new Exception("Subscription not found or does not belong to the user.");
				}
				var createPayment = await _payOSService.CreatePaymentLink(subscription);

				Transaction transaction = new Transaction
				{
					OrderCode = $"{createPayment.orderCode}",
					Type = subscription.Plan.Type,
					Amount = createPayment.amount,
					AccountNumber = createPayment.accountNumber,
					Description = createPayment.description,
					Currency = createPayment.currency,
					PaymentLinkId = createPayment.paymentLinkId,
					ExpiredAt = DateTimeOffset.FromUnixTimeSeconds(createPayment.expiredAt ?? 0).UtcDateTime,
					CheckoutUrl = createPayment.checkoutUrl,
					QRCode = createPayment.qrCode,
					Status = PaymentStatus.Pending.ToString(),
					SubscriptionId = request.SubscriptionId
				};

				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();

				return createPayment.checkoutUrl;
			}
			catch (Exception ex)
			{
				_unitOfWork.RollBack();
				throw new BaseException(StatusCodes.Status500InternalServerError, ex.Message);
			}
		}
	}
}
