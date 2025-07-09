using SmokingCessation.Application.Commands.Comment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.CommentHandler
{
    public class UpdateCommentHandler : IRequestHandler<UpdateCommentCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public UpdateCommentHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<string> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var commet = await _unitOfWork.GetRepository<BlogComment>()
                    .Entities
                    .FirstOrDefaultAsync(c => c.Id == request.UpdateCommentRequest.Id);
                if (commet == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                if (commet.UserId != _userContextService.GetUserId())
                {
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageNoPermission);
                }
                commet.CommentText = request.UpdateCommentRequest.CommentText;

                commet.UpdateModifiedProperties(null ,_userContextService.GetUserId().ToString());

                _unitOfWork.GetRepository<BlogComment>().Update(commet);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return commet.Id.ToString();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
