using MediatR;
using SmokingCessation.Domain.AuthenDTO;

namespace SmokingCessation.Application.Commands.Account
{
	public class RegisterAccountCommand : IRequest<string>
	{
		public RegisterRequest RegisterRequest { get; set; }

		public RegisterAccountCommand(RegisterRequest registerRequest)
		{
			RegisterRequest = registerRequest;
		}
	}
}
