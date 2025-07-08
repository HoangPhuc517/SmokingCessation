using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmokingCessation.Domain.Options;

namespace SmokingCessation.Domain
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddDomainDI(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<ConnectionStringOptions>(configuration.GetSection(ConnectionStringOptions.SectionName));

			services.Configure<MailOptions>(configuration.GetSection(MailOptions.SectionName));
			return services;
		}
	}
}
