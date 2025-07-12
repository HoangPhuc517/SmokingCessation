using SmokingCessation.Application.Queries.DailyProgress;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;

namespace SmokingCessation.Application.Handlers.DailyProgressHandler
{
    public class GetDailyStatisticHandler : IRequestHandler<GetDailyStatisticQuery, BaseResponse<DailyProgressStatisticResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDailyStatisticHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<DailyProgressStatisticResponse>> Handle(GetDailyStatisticQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<DailyProgress>();
            var progresses = await repo.Entities
                .Where(p => p.UserId == request.UserId).ToListAsync(cancellationToken);
            if (progresses == null || !progresses.Any())
                return BaseResponse<DailyProgressStatisticResponse>.FailResponse("No progress data found.");

            var totalDays = progresses.Count;
            var smokeFreeDays = progresses.Count(p => p.CigarettesSmoked == 0);
            var totalSaved = progresses.Sum(p => p.MoneySaved);
            var avgMood = progresses.Average(p => p.MoodRating);
            var avgCraving = progresses.Average(p => p.CravingRating);

            var result = new DailyProgressStatisticResponse
            {
                TotalDaysTracked = totalDays,
                SmokeFreeDays = smokeFreeDays,
                TotalMoneySaved = totalSaved,
                AverageMood = Math.Round(avgMood, 2),
                AverageCraving = Math.Round(avgCraving, 2)
            };

            return BaseResponse<DailyProgressStatisticResponse>.OkResponse(result, "Statistics calculated successfully");
        }
    }
}
