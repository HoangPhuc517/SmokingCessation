namespace SmokingCessation.Domain.DTOs.GroupDTO
{
	public class UpdateGroupDTO
	{
		public string Name { get; set; }
		public string? Description { get; set; }
		public bool IsPublic { get; set; }
	}
}
