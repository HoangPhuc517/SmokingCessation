using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Domain.DTOs.GroupPostDTO;
using SmokingCessation.Domain.Enums.GroupPostEnums;
using SmokingCessation.Domain.Enums;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class GetOwnPostHandler : IRequestHandler<GetOwnPostQuery, BasePaginatedList<GetOwnPostDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContext;

		public GetOwnPostHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContext)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContext = userContext;
		}
		public async Task<BasePaginatedList<GetOwnPostDTO>> Handle(GetOwnPostQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContext.GetUserId();
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			Expression<Func<GroupPost, bool>>? predicate = null;
			predicate = u => u.AuthorId == userId && u.GroupId == request.groupId;
			if (request.SpecParams.IsAnonymous.HasValue)
			{
				predicate = u => u.AuthorId == userId && u.GroupId == request.groupId && u.IsAnonymous == request.SpecParams.IsAnonymous ;
			}

			var list = await _unitOfWork
				.GetRepository<GroupPost>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				predicate: predicate,
				includes: p => p.Include(g => g.Group).Include(u => u.Author).Include(c => c.GroupComments),
				pageIndex: request.SpecParams.PageIndex,
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			return _mapper.Map<BasePaginatedList<GetOwnPostDTO>>(list);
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
