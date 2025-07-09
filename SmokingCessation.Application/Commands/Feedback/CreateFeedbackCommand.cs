

namespace SmokingCessation.Application.Commands.Feedback
{
    public class CreateFeedbackCommand : IRequest<FeedbackResponse>
    {
        public CreateFeedbackDto CreateFeedbackDto { get; set; }
        public CreateFeedbackCommand(CreateFeedbackDto createFeedbackDto) {
            CreateFeedbackDto = createFeedbackDto ?? throw new ArgumentNullException(nameof(createFeedbackDto));
        }
    }
}
