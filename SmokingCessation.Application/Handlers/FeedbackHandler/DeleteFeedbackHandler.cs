using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.FeedbackHandler
{
    public class DeleteFeedbackHandler : IRequestHandler<DeleteFeedbackCommand, BaseResponse<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public DeleteFeedbackHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<BaseResponse<bool>> Handle(DeleteFeedbackCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var repository = _unitOfWork.GetRepository<SmokingCessation.Domain.Entities.Feedback>();
                var updateFeedback = await repository.Entities.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == request.FeedbackId);

                if (updateFeedback == null)
                   return new BaseResponse<bool>(HttpStatusCode.NotFound, 404, "Feedback not found");

                var user = _unitOfWork.GetRepository<User>().Entities.FirstOrDefault(c => c.Id == request.UserId);
                if (user == null)
                    return new BaseResponse<bool>(HttpStatusCode.NotFound, ErrorCode.ErrorCodeUserNotFound, ErrorMessages.ErrorMessageUserNotFound);
                    updateFeedback.UpdateIsDeleted(true, user.Id.ToString());
                    await repository.UpdateAsync(updateFeedback);
                    await _unitOfWork.SaveAsync();
                    _unitOfWork.CommitTransaction();

                var response = new BaseResponse<bool>(HttpStatusCode.OK, 200, "Deleted");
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
