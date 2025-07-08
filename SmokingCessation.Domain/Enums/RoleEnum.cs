using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum RoleEnum
	{
		Member,
		Coach,
		Admin,
	}
}
