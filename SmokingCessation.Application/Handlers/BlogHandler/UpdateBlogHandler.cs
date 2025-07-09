

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class UpdateBlogHandler : IRequestHandler<UpdateBlogCommand, BlogResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly IUploadImageService _uploadImageService;

        public UpdateBlogHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, IUploadImageService uploadImageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _uploadImageService = uploadImageService;
        }
        public async Task<BlogResponse> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = await _unitOfWork.GetRepository<BlogPost>()
                                            .FindByAndInclude(param: _ => _.Id == request.UpdateBlogRequest.Id,
                                                              include: _ => _.User);

                if (blog == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                blog.Title = request.UpdateBlogRequest.Title;
                blog.Content = request.UpdateBlogRequest.Content;
                blog.UpdateModifiedProperties(null, _userContextService.GetUserId().ToString());
                if (request.UpdateBlogRequest.Image != null)
                {
                    var imageUrl = await _uploadImageService.UploadImageAsync(request.UpdateBlogRequest.Image);
                    blog.Image = imageUrl;
                }

                await _unitOfWork.GetRepository<BlogPost>().UpdateAsync(blog);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<BlogResponse>(blog);

            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
