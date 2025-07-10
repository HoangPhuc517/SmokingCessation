using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum SortEnum
	{
		Ascending = 0,
		Descending = 1
	}
}
