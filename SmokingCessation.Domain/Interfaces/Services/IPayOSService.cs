
using Net.payOS.Types;
using SmokingCessation.Domain.DTOs.PayOsDTO;
using SmokingCessation.Domain.Entities;
using Transaction = SmokingCessation.Domain.Entities.Transaction;

namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IPayOSService
	{
		Task<CreatePaymentResult> CreatePaymentLink(Subscription subscription);
		WebhookData HandlePaymentWebhook(WebhookType webhookData);
		Task<string> ConfirmWebhook(WebhookURL body);

	}
}
