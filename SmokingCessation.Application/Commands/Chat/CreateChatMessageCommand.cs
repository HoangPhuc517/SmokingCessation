using MediatR;
using SmokingCessation.Application.DTOs.ChatDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
