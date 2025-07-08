

using SmokingCessation.Domain.DTOs.AuthenDTO;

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
