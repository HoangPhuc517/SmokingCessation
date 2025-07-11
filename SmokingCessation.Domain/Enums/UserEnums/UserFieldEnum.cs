using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.UserSortField
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum UserFieldEnum
	{
		TotalPoint,
		DOB,
		AvailablePlan,
		CreatedTime
	}
}
