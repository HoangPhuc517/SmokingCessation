using MediatR;
using SmokingCessation.Application.DTOs.ChatDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
