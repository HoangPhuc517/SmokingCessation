using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Interfaces.Notification
{
    public interface INotificationSender
    {
        Task SendNotificationToUserAsync(Guid userId, string message);
    }
}
