using MediatR;
using Microsoft.AspNetCore.Identity;
using SmokingCessation.Application.Commands.Account;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Store;
using System.Net;

namespace SmokingCessation.Application.Handlers.Account
{


	public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, string>
	{

		private readonly UserManager<User> _userManager;
		public ConfirmEmailHandler(UserManager<User> userManager)
		{
			_userManager = userManager;
		}

		public async Task<string> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(request.ConfirmEmailRequest.Email))
			{
				throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageInvalidEmail);
			}

			var user = await _userManager.FindByEmailAsync(request.ConfirmEmailRequest.Email)
						?? throw new BaseException((int)HttpStatusCode.NotFound, ErrorMessages.ErrorMessageUserNotFound);
			if (user.EmailConfirmed == true)
			{
				throw new BaseException((int)HttpStatusCode.NotFound, ErrorMessages.ErrorMessageEmailConfirmed);
			}

			var result = await _userManager.ConfirmEmailAsync(user, request.ConfirmEmailRequest.Token);

			if (result.Succeeded)
			{
				user.EmailConfirmed = true;
				await _userManager.UpdateAsync(user);
				return SuccessMessages.SuccessMessageConfirmEmail;
			}
			else
			{
				var errorMessages = result.Errors
					.Select(e => e.Description)
					.ToList();

				throw new BaseException((int)HttpStatusCode.BadRequest,
					$"{ErrorMessages.ErrorMessageEmailConfirmationError}: {string.Join("; ", errorMessages)}");
			}
		}
	}
}
