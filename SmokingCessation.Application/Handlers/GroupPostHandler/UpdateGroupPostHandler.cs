using SmokingCessation.Application.Commands.GroupPostCommand;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class UpdateGroupPostHandler : IRequestHandler<UpdateGroupPostCommand, Unit>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly IUploadImageService _imageService;

		public UpdateGroupPostHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IUploadImageService imageService)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_imageService = imageService;
		}

		public async Task<Unit> Handle(UpdateGroupPostCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContextService.GetUserId();
				var userRole = _userContextService.GetUserRole();
				var post = await _unitOfWork.GetRepository<GroupPost>().GetByIdAsync(request.id);

				if (post == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
				}

				if (post.Id != userId && userRole != RoleNames.Admin)
				{
					throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
				}


				if (request.PostDTO.Image != null)
				{
					if (!request.PostDTO.Image.ContentType.StartsWith("image/"))
						throw new BaseException(StatusCodes.Status400BadRequest, "Image must be an image file");

					if (request.PostDTO.Image.Length > 5 * 1024 * 1024)
						throw new BaseException(StatusCodes.Status400BadRequest, "Image size must be less than 5MB");

					post.Image = await _imageService.UploadImageAsync(request.PostDTO.Image);
				}
				else 
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Image is required");
				}

				post.Title = request.PostDTO.Title;
				post.Content = request.PostDTO.Content;
				post.IsAnonymous = request.PostDTO.IsAnonymous;

				await _unitOfWork.GetRepository<GroupPost>().UpdateAsync(post);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return Unit.Value;
			}
			catch (Exception ex)
			{
				_unitOfWork.RollBack();
				throw new BaseException(StatusCodes.Status500InternalServerError, ex.Message);
			}
		}
	}
}
