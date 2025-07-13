using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetOwnPostQuery : IRequest<BasePaginatedList<GetOwnPostDTO>>
	{
		public GroupPostSpecifications SpecParams { get; set; }
		public GetOwnPostQuery(GroupPostSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
