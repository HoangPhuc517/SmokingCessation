namespace SmokingCessation.Application.Queries.Account
{
	public class GetAllUsersQuery : IRequest<BasePaginatedList<User>>
	{
		public UserSpecifications SpecParams { get; set; }

		public GetAllUsersQuery(UserSpecifications specParams)
		{
			SpecParams = specParams ?? throw new ArgumentNullException(nameof(specParams));
		}
	}
}
