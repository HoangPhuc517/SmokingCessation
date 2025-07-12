namespace SmokingCessation.Domain.DTOs.GroupMemberDTO
{
	public class GetAllMembersDTO
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string? AvatarUrl { get; set; }
		public int TotalPoint { get; set; }
		public DateTimeOffset JoinAt { get; set; }
		public string Role { get; set; }
	}
}
