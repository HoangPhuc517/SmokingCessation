using SmokingCessation.Application.Commands.GroupPostCommand;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class CreateGroupPostHandler : IRequestHandler<CreateGroupPostCommand, string>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContextService;
		private readonly IUploadImageService _imageService;
		public CreateGroupPostHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, IUploadImageService imageService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContextService = userContextService;
			_imageService = imageService;
		}

		public async Task<string> Handle(CreateGroupPostCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContextService.GetUserId();
				var group = await _unitOfWork.GetRepository<Group>()
					.FindByAndInclude(g => g.Id == request.CreateGroupPost.GroupId, m => m.GroupMembers);
				if (group == null)
					throw new BaseException(StatusCodes.Status404NotFound, "Group not found");

				if (group.GroupMembers.FirstOrDefault(u => u.UserId == userId) == null)
					throw new BaseException(StatusCodes.Status403Forbidden, "You are not allowed to create a post in this group");

				if (request.CreateGroupPost.Image != null && !request.CreateGroupPost.Image.ContentType.StartsWith("image/"))
					throw new BaseException(StatusCodes.Status400BadRequest, "Image must be an image file");

				if (request.CreateGroupPost.Image != null && request.CreateGroupPost.Image.Length > 5 * 1024 * 1024) 
					throw new BaseException(StatusCodes.Status400BadRequest, "Image size must be less than 5MB");

				var post = _mapper.Map<GroupPost>(request.CreateGroupPost);
				if (request.CreateGroupPost.Image != null)
					post.Image = await _imageService.UploadImageAsync(request.CreateGroupPost.Image);
				post.AuthorId = userId;

				await _unitOfWork.GetRepository<GroupPost>().InsertAsync(post);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return SuccessMessages.SuccessMessageCreate;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
