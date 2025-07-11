using SmokingCessation.Domain.DTOs.GroupDTO;

namespace SmokingCessation.Domain.DTOs.GroupPostDTO
{
	public class GetPostByGroupIdDTO
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public string? Image { get; set; }
		public DateTime CreateAt { get; set; } = DateTime.UtcNow;
		public int TotalReact { get; set; } = 0;
		public int TotalComment { get; set; } = 0;
		public bool IsAnonymous { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public AuthorDTO Author { get; set; }
	}
}
