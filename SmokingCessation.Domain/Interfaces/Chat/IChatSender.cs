using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Interfaces.Chat
{
    public interface IChatSender
    {
        Task SendMessageToUserAsync(Guid userId, object message);
    }
}
