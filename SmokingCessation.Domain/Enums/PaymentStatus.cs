
using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum PaymentStatus
	{
		Pending,
		Completed,
		Failed,
		Refunded,
		Canceled,
		Expired
	}
}
