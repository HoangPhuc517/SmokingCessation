using SmokingCessation.Application.Queries.GroupQuery;
using SmokingCessation.Domain.DTOs.GroupDTO;
using System.Net.WebSockets;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class GetGroupByIdHandler : IRequestHandler<GetGroupByIdQuery, GetGroupByIdDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetGroupByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<GetGroupByIdDTO> Handle(GetGroupByIdQuery request, CancellationToken cancellationToken)
		{
			var group = await _unitOfWork
				.GetRepository<Group>()
				.FirstOrDefaultWithIncludesAsync(g => g.Id == request.GroupId, g => g.Include(g => g.GroupPosts).Include(u => u.Creator));


			if (group == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
			}

			return  _mapper.Map<GetGroupByIdDTO>(group);
		}
	}
}
