using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.GroupPostEnums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum GroupPostFieldEnum
	{
		CreatedTime
	}
}
