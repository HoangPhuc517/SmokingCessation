using SmokingCessation.Domain.DTOs.GroupMemberDTO;

namespace SmokingCessation.Application.Queries.GroupMemberQuery
{
	public class GetAllMemberQuery : IRequest<BasePaginatedList<GetAllMembersDTO>>
	{
		public Guid GroupId { get; set; }
		public MemberSpecifications SpecParams { get; set; }

		public GetAllMemberQuery(Guid groupId, MemberSpecifications specParams)
		{
			SpecParams = specParams;
			GroupId = groupId;
		}
	}
	
}
