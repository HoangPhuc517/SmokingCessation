namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class UpdateResponseDTO
	{
		public Guid Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string? AvatarUrl { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Bio { get; set; }
		
	}
}
