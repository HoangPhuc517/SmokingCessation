using CloudinaryDotNet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Options;
using System.Security.Principal;


namespace SmokingCessation.Domain
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddDomainDI(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<ConnectionStringOptions>(configuration.GetSection(ConnectionStringOptions.SectionName));

			services.Configure<MailOptions>(configuration.GetSection(MailOptions.SectionName));
            services.Configure<CloudinaryOptions>(configuration.GetSection(CloudinaryOptions.SectionName));

			services.AddCloudinaryConfig(configuration);
			services.Configure<FrontEndOptions>(configuration.GetSection(FrontEndOptions.SectionName));
			services.Configure<PayOSOptions>(configuration.GetSection(PayOSOptions.SectionName));

            services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.SectionName));

            return services;
            
        }

        public static void AddCloudinaryConfig(this IServiceCollection services, IConfiguration configuration)
        {
            // Bind configuration to CloudinarySettings object
            var cloudinarySettings = configuration.GetSection(CloudinaryOptions.SectionName)
                                                  .Get<CloudinaryOptions>();

            var account = new Account(
                cloudinarySettings.CloudName,
                cloudinarySettings.ApiKey,
                cloudinarySettings.ApiSecret
            );

            var cloudinary = new Cloudinary(account);

            // Register Cloudinary instance and UploadFile service
            services.AddSingleton(cloudinary);
        }
		
	}
}
