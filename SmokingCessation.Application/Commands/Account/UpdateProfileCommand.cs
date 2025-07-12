using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Commands.Account
{
	public class UpdateProfileCommand : IRequest<UpdateResponseDTO>
	{
		public UpdateProfileDTO profileDTO { get; set; }

		public UpdateProfileCommand(UpdateProfileDTO profileDTO)
		{
			this.profileDTO = profileDTO;
		}
	}
}
