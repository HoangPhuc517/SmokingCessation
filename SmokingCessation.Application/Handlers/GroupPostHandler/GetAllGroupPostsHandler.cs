using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.DTOs.GroupPostDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupPostEnums;
using SmokingCessation.Domain.Enums.UserSortField;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class GetAllGroupPostsHandler : IRequestHandler<GetAllGroupPostsQuery, BasePaginatedList<GetAllGroupPostDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetAllGroupPostsHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}
		public async Task<BasePaginatedList<GetAllGroupPostDTO>> Handle(GetAllGroupPostsQuery request, CancellationToken cancellationToken)
		{
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			Expression<Func<User, bool>>? predicate = null;

			var list = await _unitOfWork
				.GetRepository<GroupPost>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				includes: p => p.Include(g => g.Group).Include(u => u.Author).Include(c => c.GroupComments).ThenInclude(u => u.Author),
				pageIndex: request.SpecParams.PageIndex,
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			return _mapper.Map<BasePaginatedList<GetAllGroupPostDTO>>(list);
		}

		private Expression<Func<GroupPost, object>>? GetOrderBy(GroupPostFieldEnum? field)
		{
			return field switch
			{
				GroupPostFieldEnum.CreatedTime => u => u.CreatedTime,
				_ => null
			};
		}
	}
}
