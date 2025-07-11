using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Queries.GroupQuery
{
    public class GetAllGroupsQuery : IRequest<BasePaginatedList<GetAllGroupDTO>>
    {
        public GroupSpecifications SpecParams { get; set; }
        public GetAllGroupsQuery(GroupSpecifications specParams)
        {
			SpecParams = specParams;
		}
    }
}
