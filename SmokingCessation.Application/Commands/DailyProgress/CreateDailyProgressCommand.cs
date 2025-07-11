using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.DailyProgress
{
    public class CreateDailyProgressCommand : IRequest<BaseResponse<DailyProgressResponse>>
    {
        public CreateDailyProgress CreateDailyProgressDto { get; set; }
        public Guid UserId { get; set; }
        public CreateDailyProgressCommand(CreateDailyProgress createDailyProgress, Guid userId) 
        {
            CreateDailyProgressDto = createDailyProgress;
            UserId = userId;
        }
    }
}
