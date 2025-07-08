using MediatR;
using SmokingCessation.Application.DTOs.ChatDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
