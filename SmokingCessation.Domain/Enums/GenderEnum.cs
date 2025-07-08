using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum GenderEnum
	{
		Male = 0,
		Female = 1,
		Other = 2
	}
}
