using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Queries.GroupQuery
{
	public class GetCreatedGroupsQuery : IRequest<BasePaginatedList<GetAllGroupDTO>>
	{
		public GroupSpecifications SpecParams { get; set; }
		public GetCreatedGroupsQuery(GroupSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
