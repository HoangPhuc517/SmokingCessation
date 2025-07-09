using SmokingCessation.Domain.DTOs.SubscriptionDTO;

namespace SmokingCessation.Application.Queries.SubscriptionQuery
{
	public class GetOwnSubscriptionQuery : IRequest<BasePaginatedList<GetSubscriptionDTO>>
	{
		public GetOwnSubscriptionQuery()
		{
		}
		public GetOwnSubscriptionQuery(int pageNumber, int pageSize)
		{
			PageNumber = pageNumber;
			PageSize = pageSize;
		}

		public int PageNumber { get; set; } 
		public int PageSize { get; set; }
	}
}
