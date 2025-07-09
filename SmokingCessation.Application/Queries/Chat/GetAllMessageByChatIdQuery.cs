using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Chat
{
    public class GetAllMessageByChatIdQuery : IRequest<BasePaginatedList<ChatMessageResponse>>
    {
        public Guid ChatId { get; set; }
        public BaseInputPaging InputPaging { get; set; }
        public GetAllMessageByChatIdQuery(Guid chatId, BaseInputPaging inputPaging)
        {
            ChatId = chatId;
            InputPaging = inputPaging;
        }
    }
}
