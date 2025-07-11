using SmokingCessation.Domain.Enums.UserEnums;
using SmokingCessation.Domain.Enums.UserSortField;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Domain.Specifications
{
	public class MemberSpecifications
	{
		public MemberFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
