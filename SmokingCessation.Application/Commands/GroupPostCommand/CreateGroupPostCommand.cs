using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Commands.GroupPostCommand
{
	public class CreateGroupPostCommand : IRequest<string>
	{
		public CreateGroupPostDTO CreateGroupPost { get; set; }

		public CreateGroupPostCommand(CreateGroupPostDTO createGroupPost)
		{
			CreateGroupPost = createGroupPost;
		}
	}
}
