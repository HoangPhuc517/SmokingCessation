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
		public GetAllCoachQuery(string searchTerm, int pageNumber, int pageSize)
		{
			PageNumber = pageNumber;
			PageSize = pageSize;
			SearchTerm = searchTerm ?? string.Empty;
		}
		public int PageNumber { get; set; }
		public int PageSize { get; set; }
		public string SearchTerm { get; set; } 
	}
}
