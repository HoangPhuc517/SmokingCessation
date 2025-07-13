using SmokingCessation.Application.Queries.Account;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.Account
{
	public class GetCoachByIdHandler : IRequestHandler<GetCoachByIdQuery, GetCoachByIdDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GetCoachByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<GetCoachByIdDTO> Handle(GetCoachByIdQuery request, CancellationToken cancellationToken)
		{
			var coach = await _unitOfWork.GetRepository<User>()
				.FirstOrDefaultWithIncludesAsync(u => u.Id == request.CoachId ,
				q => q.Include(b => b.BlogPosts)
					.Include(gm => gm.GroupPosts)
					.Include(gm => gm.GroupMembers)
					.ThenInclude(g => g.Group));

			if (coach == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Coach not found.");
			}

			return _mapper.Map<GetCoachByIdDTO>(coach);
		}
	}
}
