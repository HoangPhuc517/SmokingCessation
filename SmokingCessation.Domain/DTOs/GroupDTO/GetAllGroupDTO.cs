using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Domain.DTOs.GroupDTO
{
	public class GetAllGroupDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string? Description { get; set; }
		public int TotalMembers { get; set; }
		public bool IsPublic { get; set; }
		public bool IsJoined { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public OwnerDTO CreateBy { get; set; }
	}
}
