using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.TransactionEnums
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum TransactionFieldEnum
	{
		Amount,
		PaidAt,
		CreatedTime
	}
}
