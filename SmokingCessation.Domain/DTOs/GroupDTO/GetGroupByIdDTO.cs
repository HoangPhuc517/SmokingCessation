namespace SmokingCessation.Domain.DTOs.GroupDTO
{
	public class GetGroupByIdDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string? Description { get; set; }
		public int TotalMembers { get; set; }
		public int TotalPosts { get; set; }
		public bool IsPublic { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public OwnerDTO CreateBy { get; set; }
	}
}
