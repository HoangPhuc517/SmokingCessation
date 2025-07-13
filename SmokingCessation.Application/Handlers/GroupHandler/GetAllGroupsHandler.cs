using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupEnums;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class GetAllGroupsHandler : IRequestHandler<GetAllGroupsQuery, BasePaginatedList<GetAllGroupDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContextService;

		public GetAllGroupsHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContextService = userContextService;
		}

		public async Task<BasePaginatedList<GetAllGroupDTO>> Handle(GetAllGroupsQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			var list = await _unitOfWork
				.GetRepository<Group>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				pageIndex: request.SpecParams.PageIndex,
				includes: g => g.Include(u => u.Creator).Include(m => m.GroupMembers),
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			
			var mappedList  = _mapper.Map<BasePaginatedList<GetAllGroupDTO>>(list);

			 mappedList.Items.ToList().ForEach(dto =>
			{
				dto.IsJoined = list.Items.Any(entity =>
					entity.Id == dto.Id &&
					entity.GroupMembers.Any(m => m.UserId == userId)
				);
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
