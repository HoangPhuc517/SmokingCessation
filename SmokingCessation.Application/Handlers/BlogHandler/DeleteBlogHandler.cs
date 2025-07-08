

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class DeleteBlogHandler : IRequestHandler<DeleteBlogCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBlogHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = _unitOfWork.GetRepository<BlogPost>().GetById(request.Id);

                if (blog == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                blog.UpdateIsDeleted(true, blog.UserId.ToString()); // CurrentUserID

                await _unitOfWork.GetRepository<BlogPost>().UpdateAsync(blog);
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
