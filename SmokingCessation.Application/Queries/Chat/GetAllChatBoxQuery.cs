

namespace SmokingCessation.Application.Queries.Chat
{
    public class GetAllChatBoxQuery : IRequest<List<ChatBoxResponse>>
    {
        public Guid UserId { get; set; }
        public GetAllChatBoxQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
