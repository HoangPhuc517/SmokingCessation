using SmokingCessation.Domain.DTOs.AccountDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Account
{
	public class GetAllCoachQuery : IRequest<BasePaginatedList<GetCoachDTO>>
	{
		public GetAllCoachQuery(int pageNumber, int pageSize)
		{
			PageNumber = pageNumber;
			PageSize = pageSize;
		}
		public int PageNumber { get; set; }
		public int PageSize { get; set; }
	}
}
