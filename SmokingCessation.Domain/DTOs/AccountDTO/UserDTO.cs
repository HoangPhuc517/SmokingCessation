namespace SmokingCessation.Domain.DTOs.AccountDTO
{
	public class UserDTO
	{
		public Guid Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string? AvatarUrl { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Bio { get; set; }
		public string? MemberShipName { get; set; }
		public int AvailablePlan { get; set; }
		public bool IsVerify { get; set; }
		public bool? SurveyCompleted { get; set; }
		public int TotalPoint { get; set; }
		public string Status { get; set; }
		public bool EmailConfirmed { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }
		public SmokingProfileDTO? SmokingProfile { get; set; }
	}
}
