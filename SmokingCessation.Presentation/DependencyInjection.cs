using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmokingCessation.Domain.Entities;
using System.Security.Claims;
using System.Text;
using SmokingCessation.Domain.Store;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using SmokingCessation.Infrastructure.Externals.Notification;
using SmokingCessation.Infrastructure.Data;
using SmokingCessation.Infrastructure.Hubs;
using SmokingCessation.Domain.Base;
using SmokingCessation.Application;
using SmokingCessation.Infrastructure;
using SmokingCessation.Domain;
using SmokingCessation.Domain.Options;

namespace SmokingCessation.Presentation
{
	public static class DependencyInjection
	{
		public static void AddConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<ConnectionStringOptions>(configuration.GetSection(ConnectionStringOptions.SectionName));

			services.AddApplicationDI()
			   .AddInfrastructureDI()
			   .AddDomainDI(configuration);

			services.AddScoped<INotificationSender, NotificationSender>();
			services.AddSwaggerUIAuthentication();
			services.ConfigureIdentity();
			services.AddAuthenticationBearer(configuration);
			services.AddCors();
		}

		public static void ConfigureIdentity(this IServiceCollection services)
		{
			services.AddIdentity<User, IdentityRole<Guid>>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 8;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.User.AllowedUserNameCharacters =
				"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
				options.User.RequireUniqueEmail = true;

				//Config SingIn
				options.SignIn.RequireConfirmedPhoneNumber = false;
				options.SignIn.RequireConfirmedEmail = true;

			})
			.AddEntityFrameworkStores<DatabaseContext>()
			.AddDefaultTokenProviders();
		}

		public static void AddAuthenticationBearer(this IServiceCollection services, IConfiguration configuration)
		{

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.SaveToken = true;
				options.RequireHttpsMetadata = false;
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ClockSkew = TimeSpan.Zero,

					ValidAudience = configuration["JWT:ValidAudience"],
					ValidIssuer = configuration["JWT:ValidIssuer"],
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]))

				};

				options.Events = new JwtBearerEvents
				{
					OnMessageReceived = context =>
					{
						var path = context.HttpContext.Request.Path;
						if ((path.StartsWithSegments("/notificationHub") || path.StartsWithSegments("/chatHub")) &&
							context.Request.Query.TryGetValue("access_token", out var accessToken))
						{
							context.Token = accessToken.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
						}
						return Task.CompletedTask;
					},

                    OnAuthenticationFailed = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    },


                    OnChallenge = async context =>
					{
						context.HandleResponse();

						context.Response.StatusCode = StatusCodes.Status401Unauthorized;
						context.Response.ContentType = "application/json";

						var response = BaseResponse<string>.FailResponse(ErrorMessages.ErrorMessageUnauthorized, HttpStatusCode.Unauthorized);
						var json = JsonSerializer.Serialize(response);

						await context.Response.WriteAsync(json);
					},

					OnForbidden = async context =>
					{
						context.Response.StatusCode = StatusCodes.Status403Forbidden;
						context.Response.ContentType = "application/json";

						var response = BaseResponse<string>.FailResponse(ErrorMessages.ErrorMessageNoPermission, HttpStatusCode.Forbidden);
						var json = JsonSerializer.Serialize(response);

						await context.Response.WriteAsync(json);
					}
				};
			})
			.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
			.AddGoogle("Google", googleOptions =>
			{
				googleOptions.ClientId = configuration["Google:ClientId"];
				googleOptions.ClientSecret = configuration["Google:ClientSecret"];
				googleOptions.CallbackPath = "/signin-google";
				googleOptions.Scope.Add("profile");
				googleOptions.Scope.Add("email");
				googleOptions.SaveTokens = true;
				googleOptions.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "sub");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
				googleOptions.ClaimActions.MapJsonKey("picture", "picture");
			});
		}


		public static void AddSwaggerUIAuthentication(this IServiceCollection services)
		{
			services.AddSwaggerGen(c =>
			{
				var xmlFilename = $"SmokingCessation.Presentation.xml";
				c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

				c.SwaggerDoc("v1", new OpenApiInfo { Title = "PRN232.SmokingCessation.API", Version = "v1" });

				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Description = "Enter JWT token: Bearer {token}",
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.ApiKey,
					BearerFormat = "JWT",
					Scheme = "Bearer"
				});

				c.AddSecurityRequirement(new OpenApiSecurityRequirement
				{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer"
							}
						},
						new string[]{}
					}
				});
			});
		}

		public static void AddCors(this IServiceCollection services)
		{
			services.AddCors(options =>
			{
				options.AddPolicy("AllowSpecificOrigins", policy =>
				{
					policy.WithOrigins("http://localhost:3000")
						  .AllowAnyMethod()
						  .AllowAnyHeader()
						  .AllowCredentials();
				});
			});
		}
	}
}
