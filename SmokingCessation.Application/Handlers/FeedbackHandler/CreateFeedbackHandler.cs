
namespace SmokingCessation.Application.Handlers.FeedbackHandler
{
    public class CreateFeedbackHandler : IRequestHandler<CreateFeedbackCommand, FeedbackResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;     
        public CreateFeedbackHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<FeedbackResponse> Handle(CreateFeedbackCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var feedback = _mapper.Map<SmokingCessation.Domain.Entities.Feedback>(request.CreateFeedbackDto);
                var user = _unitOfWork.GetRepository<User>().Entities.FirstOrDefault(c => c.Id == request.CreateFeedbackDto.UserId);
                feedback.CreatedBy = user.FirstName; // CurrentUserID
                if (feedback == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageObjectNull);

                await _unitOfWork.GetRepository<SmokingCessation.Domain.Entities.Feedback>().InsertAsync(feedback);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                var response = _mapper.Map<FeedbackResponse>(feedback);
                return response;
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
