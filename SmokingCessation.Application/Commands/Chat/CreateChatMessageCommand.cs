

namespace SmokingCessation.Application.Commands.Chat
{
    public class CreateChatMessageCommand : IRequest<ChatMessageResponse>
    {
        public CreateChatMessageRequest CreateChatMessageRequest { get; set; }
        public CreateChatMessageCommand(CreateChatMessageRequest createChatMessageRequest)
        {
            CreateChatMessageRequest = createChatMessageRequest ?? throw new ArgumentNullException(nameof(createChatMessageRequest));
        }
    }
}
