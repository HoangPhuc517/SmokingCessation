using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.UserEnums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum UserStatus
    {
        Active,
        Pending,
        Banned,
        Deleted
    }
}
