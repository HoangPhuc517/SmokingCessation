using MediatR;
using SmokingCessation.Domain.AuthenDTO;

namespace SmokingCessation.Application.Commands.Account
{
    public class LoginAccountCommand : IRequest<AuthenResponse>
    {
        public LoginRequest LoginRequest { get; set; }
        public LoginAccountCommand(LoginRequest loginRequest)
        {
            LoginRequest = loginRequest;
        }
    }
}
