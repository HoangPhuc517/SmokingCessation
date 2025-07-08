namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IUserContextService
	{
		Guid GetUserId();
		string GetUserEmail();
		string GetUserName();
		string GetUserRole();
	}
}
