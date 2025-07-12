using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SmokingCessation.Infrastructure.Hubs
{
	[Authorize]
	public class NotificationHub : Hub
	{

    }
}
