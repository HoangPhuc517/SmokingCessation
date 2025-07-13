using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using SmokingCessation.Domain.Interfaces.AIGeneric;
using SmokingCessation.Domain.Interfaces.Notification;

namespace SmokingCessation.Infrastructure.Hubs
{
	[Authorize]
	public class NotificationHub : Hub
	{
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationHub(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public override async Task OnConnectedAsync()
        {
            using var scope = _scopeFactory.CreateScope();

            var userContext = scope.ServiceProvider.GetRequiredService<IUserContextService>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var generator = scope.ServiceProvider.GetRequiredService<IGenerateMotivationService>();
            var notificationSender = scope.ServiceProvider.GetRequiredService<INotificationSender>();

            var userId = userContext.GetUserId();
            var today = DateTime.Today;

            // Kiểm tra đã có thông báo Motivation hôm nay chưa
            var hasMotivationToday = await unitOfWork.GetRepository<Notification>().Entities.AnyAsync(
                x => x.UserId == userId &&
                     x.Type == "Motivation" &&
                     x.CreatedTime.Date == today,
                CancellationToken.None);

            if (!hasMotivationToday)
            {
                var message = await generator.GenerateMotivationalMessageAsync();

                // Gửi riêng cho user
                await notificationSender.SendNotificationToUserAsync(userId, message);

                // Lưu vào DB
                await unitOfWork.GetRepository<Notification>().InsertAsync(new Notification
                {
                    Title = "Motivation",
                    Content = message,
                    Data = null,
                    Priority = 0,
                    IsRead = false,
                    Type = "Motivation",
                    UserId = userId
                });

                await unitOfWork.SaveAsync();
            }

            await base.OnConnectedAsync();
        }
    }
}
