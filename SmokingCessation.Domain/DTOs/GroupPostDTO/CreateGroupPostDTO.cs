using Microsoft.AspNetCore.Http;
using System.Runtime.InteropServices;

namespace SmokingCessation.Domain.DTOs.GroupPostDTO
{
	public class CreateGroupPostDTO 
	{
		public Guid GroupId { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public IFormFile? Image { get; set; }
		public bool IsAnonymous { get; set; }
	}
}
