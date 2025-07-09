

namespace SmokingCessation.Infrastructure.Externals.PaymentGateway
{
	public class PayOSService : IPayOSService
	{
		private readonly PayOS _payOS;
		
		private readonly FrontEndOptions _frontEndOptions;

		public PayOSService(PayOS payOS, IOptions<FrontEndOptions> frontEndOptions)
		{
			_payOS = payOS;
			_frontEndOptions = frontEndOptions.Value;
		}
		public async Task<CreatePaymentResult> CreatePaymentLink(Subscription subscription)
		{
			try
			{
				var description = subscription.Plan.Name;

				long orderCode = long.Parse(DateTimeOffset.Now.ToString("ffffff"));
				ItemData item = new ItemData(subscription.Plan.Name, 1, (int)subscription.Plan.Price);
				List<ItemData> items = new List<ItemData> { item };

				var returnSuccessUrl = _frontEndOptions.SuccessUrl;
				var returnCancelledUrl = _frontEndOptions.CancelUrl;

				PaymentData paymentData = new PaymentData(
					orderCode,
					(int)subscription.Plan.Price,
					description,
					items,
					 returnCancelledUrl,
					 returnSuccessUrl
				);

				CreatePaymentResult createPayment = await _payOS.createPaymentLink(paymentData);

				return createPayment;
			}
			catch (Exception exception)
			{
				throw new Exception("An error occurred while creating the payment link.", exception);
			}
			
		}

		public async Task<string> ConfirmWebhook(WebhookURL body)
		{
				return await _payOS.confirmWebhook(body.webhook_url);
		}

		public WebhookData HandlePaymentWebhook(WebhookType webhookData)
		{
				return  _payOS.verifyPaymentWebhookData(webhookData);
		}

	}
}
