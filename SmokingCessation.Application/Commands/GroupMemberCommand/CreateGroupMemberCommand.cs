using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Commands.GroupMemberCommand
{
	public class CreateGroupMemberCommand : IRequest<string>
	{
		public Guid GroupId { get; set; }
		public CreateGroupMemberCommand(Guid groupId)
		{
			GroupId = groupId;
		}
	}
}
