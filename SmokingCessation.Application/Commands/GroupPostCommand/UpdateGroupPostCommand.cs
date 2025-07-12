using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Commands.GroupPostCommand
{
	public class UpdateGroupPostCommand : IRequest<Unit>
	{
		public Guid id { get; set; }
		public UpdateGroupPostDTO PostDTO {  get; set; }

		public UpdateGroupPostCommand(Guid id, UpdateGroupPostDTO postDTO)
		{
			this.id = id;
			PostDTO = postDTO;
		}
	}
}
