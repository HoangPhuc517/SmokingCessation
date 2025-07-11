using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmokingCessation.Application.Commands.Account;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Enums.UserEnums;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Store;
using System.Net;

namespace SmokingCessation.Application.Handlers.Account
{
    public class RegisterAccountHandler : IRequestHandler<RegisterAccountCommand, string>
	{
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole<Guid>> _roleManager;
		private readonly IEmailService _emailService;
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;

		public RegisterAccountHandler(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, IEmailService emailService, IMapper mapper, IUnitOfWork unitOfWork)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_emailService = emailService;
			_mapper = mapper;
			_unitOfWork = unitOfWork;
		}

		public async Task<string> Handle(RegisterAccountCommand request, CancellationToken cancellationToken)
		{
			#region Duplicate Check

			User? user = await _userManager.FindByEmailAsync(request.RegisterRequest.Email);

			if (user != null)
			{
				throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageEmailTaken);
			}

			if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.RegisterRequest.PhoneNumber))
			{
				throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessagePhoneTaken);
			}
			#endregion

			_unitOfWork.BeginTransaction();
			try
			{
				User? newUser = _mapper.Map<User>(request.RegisterRequest);

				newUser.Status = UserStatus.Active.ToString();
				newUser.CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
				newUser.LastUpdatedTime = newUser.CreatedTime;
				newUser.UserName = request.RegisterRequest.Email;
				newUser.AvatarUrl = null;

				IdentityResult? result = await _userManager.CreateAsync(newUser, request.RegisterRequest.Password);
				if (result.Succeeded)
				{
					bool roleExist = await _roleManager.RoleExistsAsync(request.RegisterRequest.Role.ToString());
					if (!roleExist)
					{
						throw new BaseException((int)HttpStatusCode.BadRequest, ErrorMessages.ErrorMessageRoleAssignmentFailed);
					}

					await _emailService.SendEmailConfirmationAsync(newUser.Email!);
					await _userManager.AddToRoleAsync(newUser, request.RegisterRequest.Role.ToString());
				}
				else
				{
					var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
					throw new BaseException((int)HttpStatusCode.BadRequest, errors);
				}
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return newUser.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
