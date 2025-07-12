using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Achievement
{
    public class CheckUserAchievementCommand : IRequest
    {
        public Guid UserId { get; set; }

        public CheckUserAchievementCommand(Guid userId)
        {
            UserId = userId;
        }
    }
}
