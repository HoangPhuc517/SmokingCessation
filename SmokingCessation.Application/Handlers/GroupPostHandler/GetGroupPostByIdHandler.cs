using SmokingCessation.Application.Queries.GroupPostsQuery;
using SmokingCessation.Domain.DTOs.GroupPostDTO;

namespace SmokingCessation.Application.Handlers.GroupPostHandler
{
	public class GetGroupPostByIdHandler : IRequestHandler<GetGroupPostByIdQuery, GetGroupPostDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetGroupPostByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<GetGroupPostDTO> Handle(GetGroupPostByIdQuery request, CancellationToken cancellationToken)
		{
			var result = await _unitOfWork
				.GetRepository<GroupPost>()
				.FirstOrDefaultWithIncludesAsync(_ => _.Id == request.Id,
				includes: p => p.Include(g => g.Group).Include(u => u.Author).Include(c => c.GroupComments).ThenInclude(u => u.Author)
				);

			return _mapper.Map<GetGroupPostDTO>(result);
		}
	}
}
