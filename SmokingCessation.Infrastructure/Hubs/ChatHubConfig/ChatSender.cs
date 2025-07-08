using Microsoft.AspNetCore.SignalR;
using SmokingCessation.Domain.Interfaces.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Infrastructure.Hubs.ChatHubConfig
{
    public class ChatSender : IChatSender
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatSender(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendMessageToUserAsync(Guid userId, object message)
        {
            await _hubContext.Clients.User(userId.ToString())
                .SendAsync("ReceiveMessage", message);
        }
    }
}
