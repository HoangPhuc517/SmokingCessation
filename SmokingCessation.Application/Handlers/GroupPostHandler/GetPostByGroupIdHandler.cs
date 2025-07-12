using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Domain.DTOs.GroupPostDTO;
using SmokingCessation.Domain.Enums.GroupPostEnums;
using SmokingCessation.Domain.Enums;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class GetPostByGroupIdHandler : IRequestHandler<GetPostByGroupIdQuery, BasePaginatedList<GetPostByGroupIdDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetPostByGroupIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}
		public async Task<BasePaginatedList<GetPostByGroupIdDTO>> Handle(GetPostByGroupIdQuery request, CancellationToken cancellationToken)
		{
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			Expression<Func<GroupPost, bool>>? predicate = null;
			predicate = u => u.GroupId == request.GroupId;
			if (request.SpecParams.IsAnonymous.HasValue)
			{
				predicate = u => u.GroupId == request.GroupId && u.IsAnonymous == request.SpecParams.IsAnonymous;
			}

			var list = await _unitOfWork
				.GetRepository<GroupPost>()
				.GetPaginationWithIncludesAsync(
				keyword: request.SpecParams.Search,
				predicate: predicate,
				includes: p => p.Include(g => g.Group).Include(u => u.Author).Include(c => c.GroupComments).ThenInclude(u => u.Author),
				pageIndex: request.SpecParams.PageIndex,
				pageSize: request.SpecParams.PageSize,
				orderBy: orderByExpr,
				isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			return _mapper.Map<BasePaginatedList<GetPostByGroupIdDTO>>(list);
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
