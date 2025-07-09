using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.FeedbackHandler
{
    public class UpdateFeedbackHandler : IRequestHandler<UpdateFeedbackCommand, FeedbackResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UpdateFeedbackHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<FeedbackResponse> Handle(UpdateFeedbackCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var repository = _unitOfWork.GetRepository<SmokingCessation.Domain.Entities.Feedback>();
                var updateFeedback = await repository.Entities.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == request.FeedbackId);

                if (updateFeedback == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Feedback not found.");

                var user = _unitOfWork.GetRepository<User>().Entities.FirstOrDefault(c => c.Id == request.UpdateFeedbackDto.UserId);
                if (user == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "User not found.");

                bool isChanged = false;

                // So sánh và chỉ cập nhật nếu khác
                if (updateFeedback.Comment != request.UpdateFeedbackDto.Comment)
                {
                    updateFeedback.Comment = request.UpdateFeedbackDto.Comment;
                    isChanged = true;
                }

                if (isChanged)
                {
                    updateFeedback.LastUpdatedBy = user.FirstName;
                    updateFeedback.LastUpdatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

                    await repository.UpdateAsync(updateFeedback);
                    await _unitOfWork.SaveAsync();
                    _unitOfWork.CommitTransaction();
                }
                else
                {
                    _unitOfWork.RollBack();
                }

                var response = _mapper.Map<FeedbackResponse>(updateFeedback);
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
