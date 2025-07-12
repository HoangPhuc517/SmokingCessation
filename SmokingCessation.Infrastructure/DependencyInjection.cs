using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SmokingCessation.Domain.Interfaces.AIGeneric;
using SmokingCessation.Domain.Interfaces.Chat;
using SmokingCessation.Domain.Interfaces.Repositories;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Options;
using SmokingCessation.Infrastructure.BackgroundJobs;
using SmokingCessation.Infrastructure.Data;
using SmokingCessation.Infrastructure.Externals.Notification;
using SmokingCessation.Infrastructure.Externals.PaymentGateway;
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
			services.AddScoped<Domain.Interfaces.Notification.INotificationSender, NotificationSender>();
            services.AddScoped<IChatSender, ChatSender>();

			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<IUserAgentService, UserArgentService>();
			services.AddScoped<IUserContextService, UserContextService>();
            services.AddScoped<IUploadImageService, UploadImageService>();
			services.AddScoped<IPayOSService, PayOSService>();
			services.AddScoped<ICreateQuitPlanAiService, CreateQuitPlanAiService>();
			services.AddScoped<IGenerateMotivationService, GenerateMotivationService>();


            services.AddSingleton(sp =>
			{
				var settings = sp.GetRequiredService<IOptions<PayOSOptions>>().Value;
				if (string.IsNullOrEmpty(settings.ClientId) ||
					string.IsNullOrEmpty(settings.ApiKey) ||
					string.IsNullOrEmpty(settings.ChecksumKey))
				{
					throw new InvalidOperationException("PayOS configuration is missing or incomplete");
				}
				return new PayOS(settings.ClientId, settings.ApiKey, settings.ChecksumKey);
			});


            // Registering the hub
            services.AddHostedService<AchievementBackgroundService>();
			services.AddHostedService<MotivationNotificationBackgroundService>();


            return services;
		}
	}
}
