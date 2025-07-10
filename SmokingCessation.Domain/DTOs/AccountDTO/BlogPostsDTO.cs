namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class BlogPostsDTO
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public string? Image { get; set; }
		public int CommentsCount { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
	}
}
