
namespace SmokingCessation.Application.Commands.Chat
{
    public class CreateChatBoxCommand : IRequest<ChatBoxResponse>
    {
        public CreateChatBoxRequest CreateChatBoxRequest { get; set; }
        public CreateChatBoxCommand(CreateChatBoxRequest createChatBoxRequest)
        {
            CreateChatBoxRequest = createChatBoxRequest ?? throw new ArgumentNullException(nameof(createChatBoxRequest));
        }
    }
}
