using SmokingCessation.Domain.Enums.GroupEnums;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupPostEnums;

namespace SmokingCessation.Domain.Specifications
{
	public class GroupPostSpecifications
	{
		public string? Search { get; set; }

		public GroupPostFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public bool? IsAnonymous { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
