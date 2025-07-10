using SmokingCessation.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.Account
{
	public class UpdateProfileHandler : IRequestHandler<UpdateProfileCommand, string>
	{

		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userService;
		private readonly IUploadImageService _imageService;

		public UpdateProfileHandler(IUnitOfWork unitOfWork, IUserContextService userService, IUploadImageService imageService)
		{
			_unitOfWork = unitOfWork;
			_userService = userService;
			_imageService = imageService;
		}

		public async Task<string> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
		{
			var userId = _userService.GetUserId();

			var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == userId) ??
							throw new BaseException((int)HttpStatusCode.Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

			user.FirstName = request.profileDTO.FirstName;
			user.LastName = request.profileDTO.LastName;
			user.DOB = request.profileDTO.DOB;
			user.Gender = request.profileDTO.Gender;
			user.Bio = request.profileDTO.Bio;

			if (request.profileDTO.AvatarUrl != null) user.AvatarUrl = await _imageService.UploadImageAsync(request.profileDTO.AvatarUrl);

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<User>().UpdateAsync(user);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return SuccessMessages.SuccessMessageTaskCompleted;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
