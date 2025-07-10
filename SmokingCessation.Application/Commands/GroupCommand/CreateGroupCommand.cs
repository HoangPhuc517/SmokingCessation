using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Commands.GroupCommand
{
	public class CreateGroupCommand : IRequest<string>
	{
		public CreateGroupDTO CreateGroupDTO { get; set; }

		public CreateGroupCommand(CreateGroupDTO createGroupDTO)
		{
			CreateGroupDTO = createGroupDTO;
		}
	}
}
