using SmokingCessation.Application.Queries.TransactionQuery;
using SmokingCessation.Domain.DTOs.TransactionDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.TransactionEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.TransactionHandler
{
	public class GetAllTransactionHandler : IRequestHandler<GetAllTransactionQuery, BasePaginatedList<GetAllTransactionDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetAllTransactionHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GetAllTransactionDTO>> Handle(GetAllTransactionQuery request, CancellationToken cancellationToken)
		{
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			Expression<Func<Transaction, bool>>? predicate = null;

			if (request.SpecParams.Status.HasValue)
			{
				predicate = u => u.Status == request.SpecParams.Status.ToString();
			}

			var list = await _unitOfWork
				.GetRepository<Transaction>()
				.GetPaginationWithIncludesAsync(
								keyword: request.SpecParams.Search,
								predicate: predicate,
								includes: t => t.Include(u => u.Subscription).ThenInclude(u => u.User),
								orderBy: orderByExpr,
								pageIndex: request.SpecParams.PageIndex,
								pageSize: request.SpecParams.PageSize,
								isDescending: request.SpecParams.Sort == SortEnum.Descending);

			return _mapper.Map<BasePaginatedList<GetAllTransactionDTO>>(list);
		}

		private Expression<Func<Transaction, object>>? GetOrderBy(TransactionFieldEnum? field)
		{
			return field switch
			{
				TransactionFieldEnum.Amount => t => t.Amount,
				TransactionFieldEnum.CreatedTime => t => t.CreatedTime,
				TransactionFieldEnum.PaidAt => t => t.PaidAt,
				_ => null
			};
		}
	}
}
