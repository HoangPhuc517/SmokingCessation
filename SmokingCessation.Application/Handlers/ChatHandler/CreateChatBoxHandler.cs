

using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class CreateChatBoxHandler : IRequestHandler<CreateChatBoxCommand, ChatBoxResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;

        public CreateChatBoxHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<ChatBoxResponse> Handle(CreateChatBoxCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            var model = request.CreateChatBoxRequest;
            try
            {
                var userCurrentId = _userContextService.GetUserId();

                var duplicate = await _unitOfWork.GetRepository<ChatBox>()
                                           .Entities
                                           .Where(_ => _.UserId == userCurrentId && _.CoachId == model.CoachId)
                                           .AnyAsync();
                if (duplicate) throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageObjectAlreadyExists);

                var chatBox = new ChatBox
                {
                    UserId = userCurrentId,
                    CoachId = model.CoachId,
                    CreatedBy = userCurrentId.ToString(),
                    Status = ChatBoxStatus.Normal.ToString()
                };

                await _unitOfWork.GetRepository<ChatBox>().InsertAsync(chatBox);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<ChatBoxResponse>(chatBox);
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
