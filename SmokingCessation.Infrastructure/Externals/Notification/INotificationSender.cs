namespace SmokingCessation.Infrastructure.Externals.Notification
{
	public interface INotificationSender
	{
		Task SendNotificationToUserAsync(Guid userId, string message);
        Task SendToAllConnectedUsersAsync(string message);
    }
}
