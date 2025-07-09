

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class CreateBlogHandler : IRequestHandler<CreateBlogCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly IUploadImageService _uploadImageService;

        public CreateBlogHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, IUploadImageService uploadImageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _uploadImageService = uploadImageService;
        }
        public async Task<string> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = _mapper.Map<BlogPost>(request.CreateBlogRequest);
                blog.UserId = _userContextService.GetUserId();
                blog.CreatedBy = blog.UserId.ToString();


                if (request.CreateBlogRequest.Image != null)
                {
                    var imageUrl = await _uploadImageService.UploadImageAsync(request.CreateBlogRequest.Image);
                    blog.Image = imageUrl;
                }

                if (blog == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageObjectNull);

                await _unitOfWork.GetRepository<BlogPost>().InsertAsync(blog);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return blog.Id.ToString();
            }
            catch 
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
