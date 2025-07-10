using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Queries.GroupQuery
{
	public class GetGroupByIdQuery : IRequest<GetGroupByIdDTO>
	{
		public Guid GroupId { get; set; }

		public GetGroupByIdQuery(Guid groupId)
		{
			GroupId = groupId;
		}
	}
}
