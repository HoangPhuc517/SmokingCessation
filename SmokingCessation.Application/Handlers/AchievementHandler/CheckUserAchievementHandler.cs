using SmokingCessation.Application.Commands.Achievement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.AchievementHandler
{
    public class CheckUserAchievementHandler : IRequestHandler<CheckUserAchievementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CheckUserAchievementHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(CheckUserAchievementCommand request, CancellationToken cancellationToken)
        {
            var userRepo = _unitOfWork.GetRepository<User>();
            var achievementRepo = _unitOfWork.GetRepository<Achievement>();
            var userAchievementRepo = _unitOfWork.GetRepository<UserAchievement>();
            var feedbackRepo = _unitOfWork.GetRepository<Feedback>();

            var user = await userRepo.GetByIdAsync(request.UserId);
            if (user == null) return;
            var allAchievements = await achievementRepo.GetAllAsync();
            var userAchievements = await userAchievementRepo.Entities
                .Where(x => x.UserId == user.Id)
                .Select(x => x.AchievementId)
                .ToListAsync();

            // Lưu achievement mới đạt được
            var newUserAchievements = new List<UserAchievement>();

            foreach (var achievement in allAchievements)
            {
                // Đã có thì bỏ qua
                if (userAchievements.Contains(achievement.Id)) continue;

                bool isEligible = false;

                switch (achievement.Criteria)
                {
                    case "Login":
                        isEligible = user.CreatedTime != default;
                        break;

                    case "7DaysProgress":
                        var dailyProgressRepo = _unitOfWork.GetRepository<DailyProgress>();
                        var progressCount = await dailyProgressRepo.Entities
                            .Where(dp => dp.UserId == user.Id)
                            .Select(dp => dp.StartDate.Date)
                            .Distinct()
                            .CountAsync(cancellationToken);
                        isEligible = progressCount >= 7;
                        break;

                    case "FirstComment":
                        var hasComment = await feedbackRepo.Entities
                            .AnyAsync(f => f.UserId == user.Id && !string.IsNullOrWhiteSpace(f.Comment), cancellationToken);
                        isEligible = hasComment;
                        break;

                    case "FirstGroupPost":
                        var postRepo = _unitOfWork.GetRepository<GroupPost>();
                        var hasPost = await postRepo.Entities
                            .AnyAsync(p => p.AuthorId == user.Id, cancellationToken);
                        isEligible = hasPost;
                        break;

                    case "SupportOther":
                        var commentRepo = _unitOfWork.GetRepository<GroupComment>();
                        var helpedOthers = await commentRepo.Entities
                            .AnyAsync(c => c.AuthorId == user.Id, cancellationToken);
                        isEligible = helpedOthers;
                        break;
                }

                if (isEligible)
                {
                    var userAchievement = new UserAchievement
                    {
                        UserId = user.Id,
                        AchievementId = achievement.Id,
                        CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7))
                    };
                    await userAchievementRepo.InsertAsync(userAchievement);
                    user.TotalPoint += achievement.Points;
                }
                await userRepo.UpdateAsync(user);
                await _unitOfWork.SaveAsync();
            }
        }
        private UserAchievement CreateUserAchievement(Guid userId, Guid achievementId)
        {
            return new UserAchievement
            {
                UserId = userId,
                AchievementId = achievementId,
                CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7))
            };
        }
    }
}
