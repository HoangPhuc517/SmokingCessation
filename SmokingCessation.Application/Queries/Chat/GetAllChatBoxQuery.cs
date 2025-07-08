using MediatR;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
