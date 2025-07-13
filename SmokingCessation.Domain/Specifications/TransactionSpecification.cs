using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.TransactionEnums;

namespace SmokingCessation.Domain.Specifications
{
	public class TransactionSpecification
	{
		public string? Search { get; set; }

		public TransactionFieldEnum? SortField { get; set; }

		public SortEnum? Sort { get; set; }

		public PaymentStatus? Status { get; set; }

		public int PageIndex { get; set; } = 1;

		public int PageSize { get; set; } = 10;
	}
}
