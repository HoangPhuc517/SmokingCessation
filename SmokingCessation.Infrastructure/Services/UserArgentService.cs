using Microsoft.AspNetCore.Http;
using SmokingCessation.Domain.AuthenDTO;
using SmokingCessation.Domain.Interfaces.Services;

namespace SmokingCessation.Infrastructure.Services
{
	public class UserArgentService(IHttpContextAccessor _contextAccessor) : IUserAgentService
	{
		public ClientInfo GetClientInfo()
		{
			var userAgent = _contextAccessor.HttpContext!.Request.Headers["User-Agent"].ToString();
			ClientInfo result = new ClientInfo()
			{
				OperatingSystem = GetOperatingSystem(userAgent),
				Browser = GetBrowserName(userAgent),
			};
			return result;
		}

		private string GetOperatingSystem(string userAgent)
		{
			if (userAgent.Contains("Windows")) return "Windows";
			if (userAgent.Contains("Macintosh")) return "Mac OS";
			if (userAgent.Contains("Linux")) return "Linux";
			if (userAgent.Contains("Android")) return "Android";
			if (userAgent.Contains("iPhone")) return "iOS";
			return "Unknown OS";
		}

		private string GetBrowserName(string userAgent)
		{
			if (userAgent.Contains("Firefox")) return "Firefox";
			if (userAgent.Contains("Chrome") && !userAgent.Contains("Chromium")) return "Chrome";
			if (userAgent.Contains("Safari") && !userAgent.Contains("Chrome")) return "Safari";
			if (userAgent.Contains("Edge")) return "Edge";
			if (userAgent.Contains("Opera") || userAgent.Contains("OPR")) return "Opera";
			return "Unknown Browser";
		}
	}
}
