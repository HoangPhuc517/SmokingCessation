using SmokingCessation.Application.Queries.Account;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.UserSortField;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.Account
{
	public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, BasePaginatedList<UserDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllUsersHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BasePaginatedList<UserDTO>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {

			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			Expression<Func<User, bool>>? predicate = null;

			if (request.SpecParams.Status.HasValue)
			{
				predicate = u => u.Status == request.SpecParams.Status.ToString();
			}


			var list = await _unitOfWork
                .GetRepository<User>()
                .GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				predicate: predicate,
				pageIndex: request.SpecParams.PageIndex,
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

            return _mapper.Map<BasePaginatedList<UserDTO>>(list);
        }

		private Expression<Func<User, object>>? GetOrderBy(UserFieldEnum? field)
		{
			return field switch
			{
				UserFieldEnum.TotalPoint => u => u.TotalPoint,
				UserFieldEnum.DOB => u => u.DOB,
				UserFieldEnum.AvailablePlan => u => u.AvailablePlan,
				UserFieldEnum.CreatedTime => u => u.CreatedTime,
				_ => null
			};
		}

	}
}
