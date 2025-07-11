using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetPostByGroupIdQuery : IRequest<BasePaginatedList<GetPostByGroupIdDTO>>
	{
		public Guid GroupId { get; set; }
		public GroupPostSpecifications SpecParams { get; set; }
		public GetPostByGroupIdQuery(Guid groupId, GroupPostSpecifications specParams)
		{
			GroupId = groupId;
			SpecParams = specParams;
		}
	}
}
