using SmokingCessation.Domain.DTOs.AuthenDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Interfaces.Services
{
    public interface IAuthenService
	{
		Task<string> Register(RegisterRequest request);
		Task<AuthenResponse> Login(LoginRequest loginModel);
		Task<AuthenResponse> RefreshToken(TokenRequest request);
		Task<string> ConfirmEmailAsync(ConfirmEmailRequest request);
		Task<string> ForgotPasswordAsync(string email);
		Task<string> ChangePasswordAsync(ChangePasswordRequest request);
		Task<string> ResetPasswordAsync(ResetPasswordRequest request);
		Task<string> HandleGoogleLoginCallback(string returnUrl);
	}
}
