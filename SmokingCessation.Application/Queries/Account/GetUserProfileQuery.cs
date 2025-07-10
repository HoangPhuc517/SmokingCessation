using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Queries.Account
{
	public class GetUserProfileQuery : IRequest<UserDTO>
	{
		public Guid? UserId { get; set; }

		public GetUserProfileQuery(Guid? userId)
		{
			UserId = userId;
		}
	}
}
