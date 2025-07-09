namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class GroupDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string? Description { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public int TotalMembers { get; set; }
		public bool IsPublic { get; set; }
	}
}
