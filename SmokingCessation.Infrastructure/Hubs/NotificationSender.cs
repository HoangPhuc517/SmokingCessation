using Microsoft.AspNetCore.SignalR;
using SmokingCessation.Domain.Interfaces.Notification;

namespace SmokingCessation.Infrastructure.Hubs
{
	public class NotificationSender : INotificationSender
  {
		private readonly IHubContext<NotificationHub> _hubContext;

		public NotificationSender(IHubContext<NotificationHub> hubContext)
		{
			_hubContext = hubContext;
		}

		public async Task SendNotificationToUserAsync(Guid userId, string message)
		{
			await _hubContext.Clients.User(userId.ToString())
				.SendAsync("ReceiveNotification", message);
            Console.WriteLine(message);
    }
    public async Task SendToAllConnectedUsersAsync(string message)
    {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", message);
    }
  }
}
