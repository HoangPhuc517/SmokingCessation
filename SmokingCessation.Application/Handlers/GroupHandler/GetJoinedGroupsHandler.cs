using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.Enums.GroupEnums;
using SmokingCessation.Domain.Enums;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class GetJoinedGroupsHandler : IRequestHandler<GetJoinedGroupsQuery, BasePaginatedList<GetAllGroupDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContextService;

		public GetJoinedGroupsHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContextService = userContextService;
		}

		public async Task<BasePaginatedList<GetAllGroupDTO>> Handle(GetJoinedGroupsQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			var list = await _unitOfWork
				.GetRepository<Group>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				predicate: g => g.GroupMembers.Any(m => m.UserId == userId),
				pageIndex: request.SpecParams.PageIndex,
				includes: g => g.Include(u => u.Creator).Include(_ => _.GroupMembers),
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			var mappedList = _mapper.Map<BasePaginatedList<GetAllGroupDTO>>(list);

			mappedList.Items.ToList().ForEach(dto =>
			{
				dto.IsJoined = list.Items.Any(g => g.Id == dto.Id && g.GroupMembers.Any(m => m.UserId == userId));
			});

			return mappedList;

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
