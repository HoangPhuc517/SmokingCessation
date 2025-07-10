namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class GetCoachByIdDTO
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string? AvatarUrl { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Bio { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public int TotalBlogPosts { get; set; } = 0;
		public int TotalGroupPosts { get; set; } = 0;
		public int TotalGroups { get; set; } = 0;
		public List<BlogPostsDTO> BlogPosts { get; set; }
		public List<GroupDTO> Groups { get; set; }
}
}
