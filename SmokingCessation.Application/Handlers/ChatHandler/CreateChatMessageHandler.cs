
namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class CreateChatMessageHandler : IRequestHandler<CreateChatMessageCommand, ChatMessageResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IChatSender _chatSender;
        private readonly IUserContextService _userContextService;

        public CreateChatMessageHandler(IUnitOfWork unitOfWork, IMapper mapper, IChatSender chatSender, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _chatSender = chatSender;
            _userContextService = userContextService;
        }
        public async Task<ChatMessageResponse> Handle(CreateChatMessageCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var chatMessage = _mapper.Map<Message>(request.CreateChatMessageRequest);

                chatMessage.IsRead = false;
                chatMessage.SenderId = _userContextService.GetUserId();

                await _unitOfWork.GetRepository<Message>().InsertAsync(chatMessage);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                var result = _mapper.Map<ChatMessageResponse>(chatMessage);

                var chatBox = await _unitOfWork.GetRepository<ChatBox>()
                                               .GetByIdAsync(chatMessage.ChatBoxId);

                var userReceiver = chatMessage.SenderId == chatBox?.UserId ? chatBox.CoachId : chatBox?.UserId;

                await _chatSender.SendMessageToUserAsync(userReceiver.Value, result);

                return result;

            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
