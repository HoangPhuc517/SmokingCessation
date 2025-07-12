using SmokingCessation.Domain.Enums.UserSortField;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupCommentEnum;

namespace SmokingCessation.Domain.Specifications
{
	public class GroupCommentSpecification
	{
		public string? Search { get; set; }

		public CommentFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
