using SmokingCessation.Domain.Enums.UserSortField;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupEnums;

namespace SmokingCessation.Domain.Specifications
{
	public class GroupSpecifications
	{
		public string? Search { get; set; }

		public GroupFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
