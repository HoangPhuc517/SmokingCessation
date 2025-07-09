using SmokingCessation.Domain.DTOs.FeedbackDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Feedback
{
    public class GetAllFeedbackQuery : IRequest<BasePaginatedList<FeedbackResponse>>
    {
        public FeedbackSpecification SpecParams { get; set; }
        public GetAllFeedbackQuery(FeedbackSpecification FeedbackSpecifications)
        {
            this.SpecParams = FeedbackSpecifications ?? throw new ArgumentNullException(nameof(FeedbackSpecifications));
        }
    }
}
