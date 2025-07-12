using SmokingCessation.Application.Queries.Dashboard;
using SmokingCessation.Domain.DTOs.DashboardDTO;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.DashboardHandler
{
	public class GeneralDashboardHandler : IRequestHandler<GeneralDashboardQuery, DashboardResponseDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public GeneralDashboardHandler(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}
		public async Task<DashboardResponseDTO> Handle(GeneralDashboardQuery request, CancellationToken cancellationToken)
		{
			var currentUsers = await _unitOfWork.GetRepository<User>().CountAsync();
			var currentGroups = await _unitOfWork.GetRepository<Group>().CountAsync();
			var currentFeedbacks = await _unitOfWork.GetRepository<Feedback>().CountAsync();
			var currentRevenues = await _unitOfWork.GetRepository<Transaction>()
				.Entities.Where(t => t.Status == PaymentStatus.Completed.ToString()).SumAsync(t => t.Amount);

			var lastMonth = DateTime.Now.AddMonths(-1);

			var lastMonthUsers = await _unitOfWork.GetRepository<User>()
				.Entities.CountAsync(u => u.CreatedTime <= lastMonth);
			var lastMonthGroups = await _unitOfWork.GetRepository<Group>()
				.Entities.CountAsync(g => g.CreatedTime <= lastMonth);
			var lastMonthFeedbacks = await _unitOfWork.GetRepository<Feedback>()
				.Entities.CountAsync(f => f.CreatedTime <= lastMonth);
			var lastMonthRevenues = await _unitOfWork.GetRepository<Transaction>()
				.Entities.Where(t => t.Status == PaymentStatus.Completed.ToString() && t.CreatedTime <= lastMonth).SumAsync(t => t.Amount);

			var usersIncrease = currentUsers - lastMonthUsers;
			var groupsIncrease = currentGroups - lastMonthGroups;
			var feedbacksIncrease = currentFeedbacks - lastMonthFeedbacks;
			var revenuesIncrease = currentRevenues - lastMonthRevenues;

			return new DashboardResponseDTO
			{
				Users = new CardObject
				{
					Total = currentUsers,
					Increase = usersIncrease,
					Percentage = lastMonthUsers > 0 ? Math.Round((double)usersIncrease / lastMonthUsers * 100, 2) : 0,
					Trend = usersIncrease >= 0 ? "up" : "down"
				},
				Groups = new CardObject
				{
					Total = currentGroups,
					Increase = groupsIncrease,
					Percentage = lastMonthGroups > 0 ? Math.Round((double)groupsIncrease / lastMonthGroups * 100, 2) : 0,
					Trend = groupsIncrease >= 0 ? "up" : "down"
				},
				Feedbacks = new CardObject
				{
					Total = currentFeedbacks,
					Increase = feedbacksIncrease,
					Percentage = lastMonthFeedbacks > 0 ? Math.Round((double)feedbacksIncrease / lastMonthFeedbacks * 100, 2) : 0,
					Trend = feedbacksIncrease >= 0 ? "up" : "down"
				},
				Revenues = new CardObject
				{
					Total = (int)currentRevenues,
					Increase = (int)revenuesIncrease,
					Percentage = lastMonthRevenues > 0 ? Math.Round((double)revenuesIncrease / (double)lastMonthRevenues * 100, 2) : 0,
					Trend = revenuesIncrease >= 0 ? "up" : "down"
				}
			};
		}
	}
}
