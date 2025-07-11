using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.GroupEnums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum GroupFieldEnum
	{
		CreatedTime,
		TotalMembers
	}
}
