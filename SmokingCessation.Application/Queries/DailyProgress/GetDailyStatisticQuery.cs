using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
namespace SmokingCessation.Application.Queries.DailyProgress
{
    public class GetDailyStatisticQuery : IRequest<BaseResponse<DailyProgressStatisticResponse>>
    {
        public Guid UserId { get; set; }
        public GetDailyStatisticQuery(Guid userId) 
        {
            UserId = userId;
        }
    }
}
