using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupEnums;
using SmokingCessation.Domain.Enums.UserSortField;
using System;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class GetAllGroupsHandler : IRequestHandler<GetAllGroupsQuery, BasePaginatedList<GetAllGroupDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetAllGroupsHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GetAllGroupDTO>> Handle(GetAllGroupsQuery request, CancellationToken cancellationToken)
		{

			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			var list = await _unitOfWork
				.GetRepository<Group>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				pageIndex: request.SpecParams.PageIndex,
				includes: g => g.Include(u => u.Creator),
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			return _mapper.Map<BasePaginatedList<GetAllGroupDTO>>(list);

		}

		private Expression<Func<Group, object>>? GetOrderBy(GroupFieldEnum? field)
		{
			return field switch
			{
				GroupFieldEnum.TotalMembers => u => u.TotalMembers,
				GroupFieldEnum.CreatedTime => u => u.CreatedTime,
				_ => null
			};
		}
	}
}
