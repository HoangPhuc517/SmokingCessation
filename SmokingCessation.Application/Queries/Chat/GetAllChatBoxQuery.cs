

namespace SmokingCessation.Application.Queries.Chat
{
    public class GetAllChatBoxQuery : IRequest<BasePaginatedList<ChatBoxCustomResponse>>
    {
        public BaseInputPaging BaseInputPaging { get; set; }
        public GetAllChatBoxQuery(BaseInputPaging baseInputPaging)
        {
            BaseInputPaging = baseInputPaging;
        }
    }
}
