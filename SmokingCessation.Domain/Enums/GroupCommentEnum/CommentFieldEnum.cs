using System.Text.Json.Serialization;

namespace SmokingCessation.Domain.Enums.GroupCommentEnum
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum CommentFieldEnum
	{
		CreatedTime
	}
}
