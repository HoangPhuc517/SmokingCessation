namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IEmailService
	{
		Task SendEmailConfirmationAsync(string destMail);
		Task SendPasswordRecoveryEmailAsync(string destMail);
		Task SendEmailWelcomeUserAsync(string destMail);
	}
}
