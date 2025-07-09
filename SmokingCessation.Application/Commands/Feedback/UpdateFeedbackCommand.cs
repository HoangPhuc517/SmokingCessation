namespace SmokingCessation.Application.Commands.Feedback
{
	public class UpdateFeedbackCommand : IRequest<FeedbackResponse>
    {
        public Guid FeedbackId { get; set; }
        public UpdateFeedbackDto UpdateFeedbackDto {  get; set; }
        public UpdateFeedbackCommand(Guid Id,UpdateFeedbackDto updateFeedbackDto) 
        {
            FeedbackId = Id;
            UpdateFeedbackDto = updateFeedbackDto ?? throw new ArgumentNullException(nameof(updateFeedbackDto));
        }
    }
}
