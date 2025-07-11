using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SmokingCessation.Domain.Interfaces.AIGeneric;
using SmokingCessation.Infrastructure.Externals.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Infrastructure.BackgroundJobs
{
    public class MotivationNotificationBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MotivationNotificationBackgroundService> _logger;

        public MotivationNotificationBackgroundService(IServiceScopeFactory scopeFactory, ILogger<MotivationNotificationBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var targetTime = DateTime.Today.AddHours(8); // 8:00 AM

                if (now > targetTime)
                    targetTime = targetTime.AddDays(1); // nếu đã quá giờ thì đợi tới sáng hôm sau

                var delay = targetTime - now;

                _logger.LogInformation("Waiting {Delay} to send daily motivation.", delay);
                await Task.Delay(delay, stoppingToken);

                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var generator = scope.ServiceProvider.GetRequiredService<IGenerateMotivationService>();
                    var notificationSender = scope.ServiceProvider.GetRequiredService<INotificationSender>();

                    var message = await generator.GenerateMotivationalMessageAsync();

                    // Gửi đến tất cả user đang kết nối (Broadcast)
                    await notificationSender.SendToAllConnectedUsersAsync(message);
                    _logger.LogInformation("Motivation message sent to connected users at {Time}.", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending motivation message.");
                }
            }
        }
    }
}
