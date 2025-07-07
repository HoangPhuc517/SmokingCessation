using MediatR.NotificationPublishers;
using Microsoft.Extensions.DependencyInjection;
using SmokingCessation.Application.Mappers;

namespace SmokingCessation.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplicationDI(this IServiceCollection services)
		{
			services.AddMediatR(cfg =>
			{
				cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
				cfg.NotificationPublisher = new TaskWhenAllPublisher();
			});

			services.AddAutoMapper(typeof(MappingProfile).Assembly);

            return services;
		}
	}
}
