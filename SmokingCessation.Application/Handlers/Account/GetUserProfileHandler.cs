using SmokingCessation.Application.Queries.Account;
using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Handlers.Account
{
	public class GetUserProfileHandler : IRequestHandler<GetUserProfileQuery, UserDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContext;

		public GetUserProfileHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContext)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContext = userContext;
		}

		public async Task<UserDTO> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
		{
			var query =  _unitOfWork.GetRepository<User>().Entities;
			if (request.UserId == null)
			{
				query = query.Where(u => u.Id == _userContext.GetUserId());
			}
			else
			{
				query = query.Where(u => u.Id == request.UserId);
			}

			var result = await query.Include(u => u.SmokingProfile).FirstOrDefaultAsync();

			if (result == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
			}

			return _mapper.Map<UserDTO>(result);
        }
	}
}
