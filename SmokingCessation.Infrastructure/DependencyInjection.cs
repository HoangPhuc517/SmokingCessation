using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SmokingCessation.Domain.Interfaces.Chat;
using SmokingCessation.Domain.Interfaces.Repositories;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Options;
using SmokingCessation.Infrastructure.BackgroundJobs;
using SmokingCessation.Infrastructure.Data;
using SmokingCessation.Infrastructure.Externals.Notification;
using SmokingCessation.Infrastructure.Hubs;
using SmokingCessation.Infrastructure.Hubs.ChatHubConfig;
using SmokingCessation.Infrastructure.Repositories;
using SmokingCessation.Infrastructure.Services;

namespace SmokingCessation.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
		{
			
			services.AddDbContext<DatabaseContext>((provider, options) =>
			{
				options.UseSqlServer(provider.GetRequiredService<IOptionsSnapshot<ConnectionStringOptions>>().Value.DefaultConnection);
			});

			services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
			services.AddScoped<INotificationSender, NotificationSender>();
            services.AddScoped<IChatSender, ChatSender>();


			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<IUserAgentService, UserArgentService>();
			services.AddScoped<IUserContextService, UserContextService>();
            services.AddScoped<IUploadImageService, UploadImageService>();
			services.AddHostedService<AchievementBackgroundService>();
            return services;
		}
	}
}
