using MediatR;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Specifications;

namespace SmokingCessation.Application.Queries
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
