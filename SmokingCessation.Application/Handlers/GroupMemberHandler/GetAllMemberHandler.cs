using SmokingCessation.Application.Queries.GroupMemberQuery;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.DTOs.GroupMemberDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupEnums;
using SmokingCessation.Domain.Enums.UserEnums;
using SmokingCessation.Domain.Enums.UserSortField;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupMemberHandler
{
	public class GetAllMemberHandler : IRequestHandler<GetAllMemberQuery, BasePaginatedList<GetAllMembersDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetAllMemberHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}
		public async Task<BasePaginatedList<GetAllMembersDTO>> Handle(GetAllMemberQuery request, CancellationToken cancellationToken)
		{
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			var list = await _unitOfWork
				.GetRepository<GroupMember>()
				.GetPaginationWithIncludesAsync(
				pageIndex: request.SpecParams.PageIndex,
				includes: g => g.Include(u => u.User),
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			return _mapper.Map<BasePaginatedList<GetAllMembersDTO>>(list);
		}

		private Expression<Func<GroupMember, object>>? GetOrderBy(MemberFieldEnum? field)
		{
			return field switch
			{
				MemberFieldEnum.TotalPoint => u => u.User.TotalPoint,
				MemberFieldEnum.JoinAt => u => u.CreatedTime,
				_ => null
			};
		}
	}
}
