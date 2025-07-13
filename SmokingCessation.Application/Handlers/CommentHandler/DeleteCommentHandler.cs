using SmokingCessation.Application.Commands.Comment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.CommentHandler
{
    public class DeleteCommentHandler : IRequestHandler<DeleteCommentCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        public DeleteCommentHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var comment = await _unitOfWork.GetRepository<BlogComment>()
                                         .Entities
                                         .FirstOrDefaultAsync(c => c.Id == request.CommentId);

                if (comment == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                comment.UpdateIsDeleted(true, _userContextService.GetUserId().ToString());

                _unitOfWork.GetRepository<BlogComment>().Update(comment);

                var blog = await _unitOfWork.GetRepository<BlogPost>()
                                         .Entities
                                         .FirstOrDefaultAsync(b => b.Id == comment.PostId);
                if (blog == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                blog.CommentsCount--;
                _unitOfWork.GetRepository<BlogPost>().Update(blog);

                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return SuccessMessages.SuccessMessageObjectDeleted;
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
