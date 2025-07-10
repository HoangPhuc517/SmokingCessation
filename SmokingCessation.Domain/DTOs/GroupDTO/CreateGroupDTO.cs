namespace SmokingCessation.Domain.DTOs.GroupDTO
{
	public class CreateGroupDTO
	{
		public string Name { get; set; }
		public string? Description { get; set; }
		public bool IsPublic { get; set; }
	}
}
