


using SmokingCessation.Application.Queries.Account;

namespace SmokingCessation.Application.Handlers
{
	public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, BasePaginatedList<User>>
	{
		 private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;

		public GetAllUsersHandler(IUnitOfWork unitOfWork, IUserContextService userContextService )
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
		}

		public async Task<BasePaginatedList<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
		{
            return await _unitOfWork
				.GetRepository<User>()
				.GetPagging(_unitOfWork.GetRepository<User>().Entities, request.SpecParams.PageIndex, request.SpecParams.PageSize);
		}
	}
}
