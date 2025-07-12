using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Handlers.Account
{
	public class UpdateProfileHandler : IRequestHandler<UpdateProfileCommand, UpdateResponseDTO>
	{

		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userService;
		private readonly IMapper _mapper;
		private readonly IUploadImageService _imageService;

		public UpdateProfileHandler(IUnitOfWork unitOfWork, IUserContextService userService, IUploadImageService imageService, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_userService = userService;
			_imageService = imageService;
			_mapper = mapper;
		}

		public async Task<UpdateResponseDTO> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userService.GetUserId();

				var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == userId) ??
								throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

				user.FirstName = request.profileDTO.FirstName;
				user.LastName = request.profileDTO.LastName;
				user.DOB = request.profileDTO.DOB;
				user.Gender = request.profileDTO.Gender;
				user.Bio = request.profileDTO.Bio;

				if (request.profileDTO.AvatarUrl != null) user.AvatarUrl = await _imageService.UploadImageAsync(request.profileDTO.AvatarUrl);

				await _unitOfWork.GetRepository<User>().UpdateAsync(user);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();

				return _mapper.Map<UpdateResponseDTO>(user);
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
