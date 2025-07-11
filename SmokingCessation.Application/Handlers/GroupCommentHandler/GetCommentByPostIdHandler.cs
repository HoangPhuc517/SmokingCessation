using SmokingCessation.Application.Queries.GroupCommentQuery;
using SmokingCessation.Domain.DTOs.PostCommentDTO;
using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Enums.GroupCommentEnum;
using System.Linq.Expressions;

namespace SmokingCessation.Application.Handlers.GroupCommentHandler
{
	public class GetCommentByPostIdHandler : IRequestHandler<GetCommentByPostIdQuery, BasePaginatedList<GroupCommentDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetCommentByPostIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GroupCommentDTO>> Handle(GetCommentByPostIdQuery request, CancellationToken cancellationToken)
		{
			var orderByExpr = GetOrderBy(request.SpecParams.SortField);

			var parentComments = await _unitOfWork
				.GetRepository<GroupComment>()
				.GetPaginationWithIncludesAsync(
					keyword: request.SpecParams.Search,
					predicate: p => p.PostId == request.PostId && p.ParentCommentId == null,
					includes: p => p.Include(g => g.Author),
					pageIndex: request.SpecParams.PageIndex,
					pageSize: request.SpecParams.PageSize,
					orderBy: orderByExpr,
					isDescending: request.SpecParams.Sort == SortEnum.Descending
				);

			var allReplies = await _unitOfWork
				.GetRepository<GroupComment>()
				.Entities.Where(p => p.PostId == request.PostId && p.ParentCommentId != null).ToListAsync();

			var parentDtos = parentComments.Items.Select(parent => {
				var dto = _mapper.Map<GroupCommentDTO>(parent);
				dto.TotalReplies = allReplies.Count(r => r.ParentCommentId == parent.Id);
				return dto;
			}).ToList();

			return new BasePaginatedList<GroupCommentDTO>(parentDtos, parentComments.TotalItems, request.SpecParams.PageIndex, request.SpecParams.PageSize);
		}

		private Expression<Func<GroupComment, object>>? GetOrderBy(CommentFieldEnum? field)
		{
			return field switch
			{
				CommentFieldEnum.CreatedTime => u => u.CreatedTime,
				_ => null
			};
		}
	}
}
