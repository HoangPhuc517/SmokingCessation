using Microsoft.AspNetCore.Http;

namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class UpdateProfileDTO
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public IFormFile? AvatarUrl { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Bio { get; set; }
	}
}
