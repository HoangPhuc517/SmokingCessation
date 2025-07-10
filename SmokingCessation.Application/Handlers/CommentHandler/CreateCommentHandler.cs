using SmokingCessation.Application.Commands.Comment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.CommentHandler
{
    public class CreateCommentHandler : IRequestHandler<CreateCommentCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly IUploadImageService _uploadImageService;

        public CreateCommentHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, IUploadImageService uploadImageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _uploadImageService = uploadImageService;
        }
        public async Task<string> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var comment = new BlogComment
                {
                    CommentText = request.CreateCommentRequest.CommentText,
                    ParentID = request.CreateCommentRequest.ParentID,
                    UserId = _userContextService.GetUserId(),
                    PostId = request.CreateCommentRequest.PostId,
                };
                await _unitOfWork.GetRepository<BlogComment>().InsertAsync(comment);

                var blogPost = await _unitOfWork.GetRepository<BlogPost>().GetByIdAsync(request.CreateCommentRequest.PostId);
                blogPost.CommentsCount++;
                _unitOfWork.GetRepository<BlogPost>().Update(blogPost);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return comment.Id.ToString();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
