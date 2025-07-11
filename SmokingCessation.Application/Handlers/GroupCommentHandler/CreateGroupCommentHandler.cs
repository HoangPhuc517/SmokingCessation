using SmokingCessation.Application.Commands.GroupCommentCommand;

namespace SmokingCessation.Application.Handlers.GroupCommentHandler
{
	public class CreateGroupCommentHandler : IRequestHandler<CreateGroupCommentCommand, string>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContextService;
		public CreateGroupCommentHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContextService = userContextService;
		}

		public async Task<string> Handle(CreateGroupCommentCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContextService.GetUserId();
			
				if (request.PostId == Guid.Empty)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Post ID cannot be empty");
				}
				if (string.IsNullOrWhiteSpace(request.CommentText))
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Comment text cannot be empty.");
				}

				var postExists = await _unitOfWork.GetRepository<GroupPost>().Entities.FirstOrDefaultAsync(p => p.Id == request.PostId);

				if (postExists == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, "Post does not exist.");
				}

				var comment = new GroupComment
				{
					PostId = request.PostId,
					CommentText = request.CommentText,
					ParentCommentId = request.ParentCommentId,
					AuthorId = userId
				};

				await _unitOfWork.GetRepository<GroupComment>().InsertAsync(comment);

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
