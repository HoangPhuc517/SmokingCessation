

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class DeleteBlogHandler : IRequestHandler<DeleteBlogCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public DeleteBlogHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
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
                blog.UpdateIsDeleted(true, _userContextService.GetUserId().ToString()); 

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
