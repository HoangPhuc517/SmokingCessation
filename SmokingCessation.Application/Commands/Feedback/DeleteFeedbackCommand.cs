using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Feedback
{
    public class DeleteFeedbackCommand : IRequest<BaseResponse<bool>>
    {
        public Guid UserId { get; set; }
        public Guid FeedbackId { get; set; }
        public DeleteFeedbackCommand(Guid userId, Guid feedbackId)
        {
            UserId = userId;
            FeedbackId = feedbackId;
        }
    }
}
