
using SmokingCessation.Domain.DTOs.AuthenDTO;

namespace SmokingCessation.Application.Commands.Account
{
    public class ConfirmEmailCommand : IRequest<string>
	{
		public ConfirmEmailRequest ConfirmEmailRequest { get; set; }

		public ConfirmEmailCommand(ConfirmEmailRequest confirmEmailRequest)
		{
			ConfirmEmailRequest = confirmEmailRequest;
		}
	}
}
