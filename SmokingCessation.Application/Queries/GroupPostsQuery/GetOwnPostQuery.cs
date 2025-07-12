using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetOwnPostQuery : IRequest<BasePaginatedList<GetOwnPostDTO>>
	{
		public Guid groupId { get; set; }
		public GroupPostSpecifications SpecParams { get; set; }
		public GetOwnPostQuery(Guid groupId, GroupPostSpecifications specParams)
		{
			this.groupId = groupId;
			SpecParams = specParams;
		}
	}
}
