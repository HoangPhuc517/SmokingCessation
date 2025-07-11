using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SmokingCessation.Application.Commands.Achievement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Infrastructure.BackgroundJobs
{
    public class AchievementBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AchievementBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();

                var userRepo = scope.ServiceProvider.GetRequiredService<IUnitOfWork>()
                                                    .GetRepository<User>();

                var users = await userRepo.GetAllAsync();

                foreach (var user in users)
                {
                    await sender.Send(new CheckUserAchievementCommand(user.Id));
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
