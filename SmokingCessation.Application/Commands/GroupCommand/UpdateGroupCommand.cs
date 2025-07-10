using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Application.Commands.GroupCommand
{
	public class UpdateGroupCommand : IRequest<Unit>
	{
		public Guid id { get; set; }
		public UpdateGroupDTO groupDTO;
		
		public UpdateGroupCommand(Guid id, UpdateGroupDTO groupDTO)
		{
			this.groupDTO = groupDTO;
			this.id = id;
		}
	}
}
