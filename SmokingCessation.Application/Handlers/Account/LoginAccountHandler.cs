using MediatR;
using Microsoft.AspNetCore.Identity;
using SmokingCessation.Application.Commands.Account;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Enums.UserEnums;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Store;
using System.Net;

namespace SmokingCessation.Application.Handlers.Account
{
    public class LoginAccountHandler : IRequestHandler<LoginAccountCommand, AuthenResponse>
	{

		private readonly UserManager<User> _userManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IJwtTokenService _jwtTokenService;


		public LoginAccountHandler(UserManager<User> userManager, SignInManager<User> signInManager, IJwtTokenService jwtTokenService)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_jwtTokenService = jwtTokenService;
		}
		public async Task<AuthenResponse> Handle(LoginAccountCommand request, CancellationToken cancellationToken)
		{
			try
			{
				User? user = await _userManager.FindByEmailAsync(request.LoginRequest.Email)
			 ?? throw new BaseException(((int)HttpStatusCode.BadRequest), ErrorMessages.ErrorMessageIncorrectEmail);

				if (user.DeletedTime.HasValue)
				{
					throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageUserDeleted);
				}

				if (user.Status != UserStatus.Active.ToString())
				{
					throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageUserIsUnactive);
				}

				if (!user.EmailConfirmed)
				{
					throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageInvalidEmail);
				}

				SignInResult result = await _signInManager.PasswordSignInAsync(request.LoginRequest.Email, request.LoginRequest.Password, false, false);
				if (!result.Succeeded)
				{
					throw new BaseException((int)HttpStatusCode.Unauthorized, ErrorMessages.ErrorMessageIncorrectPassword);
				}

				string token = await _jwtTokenService.GenerateJwtToken(user);
				string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);
				await _userManager.UpdateAsync(user);

				return new AuthenResponse
				{
					AccessToken = token,
					RefreshToken = refreshToken,
				};
			}
			catch
			{
				throw;
			}
		}
	}
}
