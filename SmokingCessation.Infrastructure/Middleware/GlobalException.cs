using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Infrastructure.Logs;
using System.Net;
using System.Text.Json;

namespace SmokingCessation.Infrastructure.Middleware
{
	public class GlobalException(RequestDelegate next)
	{
		public async Task InvokeAsync(HttpContext context)
		{
			string message = "Sorry. An unexpected error occurred. Please try again later.";
			int statusCode = (int)HttpStatusCode.InternalServerError;
			string title = "Internal Server Error";
			try
			{
				await next(context);

				if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
				{
					title = "Warning";
					message = "Too many request made";
					statusCode = StatusCodes.Status429TooManyRequests;
					await ModifyHeader(context, title, message, statusCode);
				}

				if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
				{
					title = "Alert";
					message = "You are not authorized to access this resource.";
					statusCode = StatusCodes.Status401Unauthorized;
					await ModifyHeader(context, title, message, statusCode);
				}

				if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
				{
					title = "Forbidden";
					message = "You do not have permission to access this resource.";
					statusCode = StatusCodes.Status403Forbidden;
					await ModifyHeader(context, title, message, statusCode);
				}
			}
			catch (Exception ex)
			{
				LogException.LogExceptions(ex);

				if (ex is TaskCanceledException || ex is TimeoutException)
				{
					title = "Out of time";
					message = "The request has timed out. Please try again later.";
					statusCode = StatusCodes.Status408RequestTimeout;
				}
				await ModifyHeader(context, title, message, statusCode);
			}
		}

		private static async Task ModifyHeader(HttpContext context, string title, string message, int statusCode)
		{
			context.Response.ContentType = "application/json";
			await context.Response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails
			{
				Status = statusCode,
				Title = title,
				Detail = message
			}), CancellationToken.None);
		}
	}
}
