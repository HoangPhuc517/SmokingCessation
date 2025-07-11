using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Queries.Account
{
	public class GetAllUsersQuery : IRequest<BasePaginatedList<UserDTO>>
	{
		public UserSpecifications SpecParams { get; set; }

		public GetAllUsersQuery(UserSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
