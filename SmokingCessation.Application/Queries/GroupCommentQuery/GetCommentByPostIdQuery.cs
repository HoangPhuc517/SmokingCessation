using SmokingCessation.Domain.DTOs.PostCommentDTO;

namespace SmokingCessation.Application.Queries.GroupCommentQuery
{
	public class GetCommentByPostIdQuery : IRequest<BasePaginatedList<GroupCommentDTO>>
	{
		public Guid PostId { get; set; }
		public GroupCommentSpecification SpecParams { get; set; }

		public GetCommentByPostIdQuery(Guid postId, GroupCommentSpecification specification)
		{
			PostId = postId;
			SpecParams = specification;
		}
	}
}
