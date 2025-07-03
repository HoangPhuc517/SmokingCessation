using LocalExplorer.Services.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmokingCessation.Domain.Interfaces.Repositories;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Options;
using SmokingCessation.Infrastructure.Data;
using SmokingCessation.Infrastructure.Externals.Notification;
using SmokingCessation.Infrastructure.Hubs;
using SmokingCessation.Infrastructure.Repositories;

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
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<INotificationSender, NotificationSender>();

			return services;
		}
	}
}
