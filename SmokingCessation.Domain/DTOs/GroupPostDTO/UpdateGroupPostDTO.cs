using Microsoft.AspNetCore.Http;

namespace SmokingCessation.Domain.DTOs.GroupPostDTO
{
	public class UpdateGroupPostDTO
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public IFormFile? Image { get; set; }
		public bool IsAnonymous { get; set; }
	}
}
