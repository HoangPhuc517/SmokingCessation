using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetGroupPostByIdQuery : IRequest<GetGroupPostDTO>
	{
		public Guid Id { get; set; }

		public GetGroupPostByIdQuery(Guid id)
		{
			Id = id;
		}
	}
}
