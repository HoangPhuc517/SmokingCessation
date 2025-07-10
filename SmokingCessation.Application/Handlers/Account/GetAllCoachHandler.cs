using SmokingCessation.Application.Queries.Account;
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.Account
{
	public class GetAllCoachHandler : IRequestHandler<GetAllCoachQuery, BasePaginatedList<GetCoachDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly UserManager<User> _userManager;

		public GetAllCoachHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<User> userManager)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userManager = userManager;
		}

		public async Task<BasePaginatedList<GetCoachDTO>> Handle(GetAllCoachQuery request, CancellationToken cancellationToken)
		{

			var usersWithBlogPosts = await _unitOfWork.GetRepository<User>()
				.Entities.Where(u => u.Status == Status.Active.ToString() && u.FirstName.Contains(request.SearchTerm)  || u.LastName.Contains(request.SearchTerm))
				.Include(u => u.BlogPosts)
				.ToListAsync();

			var coaches = new List<User>();

			foreach (var user in usersWithBlogPosts)
			{
				var roles = await _userManager.GetRolesAsync(user);
				if (roles.Contains(RoleNames.Coach.ToString()))
				{
					coaches.Add(user);
				}
			}

			var result = new BasePaginatedList<User>(coaches, coaches.Count, request.PageNumber, request.PageSize);

			return _mapper.Map<BasePaginatedList<GetCoachDTO>>(result);
		}
	}
}
