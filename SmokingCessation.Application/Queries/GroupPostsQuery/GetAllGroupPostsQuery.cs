using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetAllGroupPostsQuery : IRequest<BasePaginatedList<GetGroupPostDTO>>
	{
		public GroupPostSpecifications SpecParams { get; set; }

		public GetAllGroupPostsQuery(GroupPostSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
