
namespace SmokingCessation.Infrastructure.Services
{
	public class UserContextService : IUserContextService
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public UserContextService(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public Guid GetUserId()
		{
			var userIdString = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(userIdString))
				throw new BaseException((int)HttpStatusCode.Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

			if (!Guid.TryParse(userIdString, out var userId))
				throw new BaseException((int)HttpStatusCode.Unauthorized, ErrorMessages.ErrorMessageInvalidToken);

			return userId;
		}

		public string GetUserEmail()
		{
			return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
		}

		public string GetUserName()
		{
			return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
		}

		public string GetUserRole()
		{
			return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
		}
	}
}
