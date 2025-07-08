


namespace SmokingCessation.Application.Queries.Chat
{
    public class GetChatBoxByIdQuery : IRequest<ChatBoxResponse>
    {
        public Guid Id { get; set; }
        public GetChatBoxByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
