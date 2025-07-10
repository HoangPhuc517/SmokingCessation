using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.UserEnums;
using SmokingCessation.Domain.Enums.UserSortField;
namespace SmokingCessation.Domain.Specifications
{
	public class UserSpecifications 
	{
		public string? Search { get; set; }

		public UserFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public UserStatus? Status { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
