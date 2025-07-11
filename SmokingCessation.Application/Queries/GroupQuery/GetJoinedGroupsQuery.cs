using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Queries.GroupQuery
{
	public class GetJoinedGroupsQuery : IRequest<BasePaginatedList<GetAllGroupDTO>>
	{
		public GroupSpecifications SpecParams { get; set; }
		public GetJoinedGroupsQuery(GroupSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
