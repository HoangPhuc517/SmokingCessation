namespace SmokingCessation.Application.Commands.GroupCommentCommand
{
	public class CreateGroupCommentCommand : IRequest<string>
	{
		public Guid PostId { get; set; }
		public string CommentText { get; set; }
		public Guid? ParentCommentId { get; set; }
		public CreateGroupCommentCommand(Guid postId, string commentText, Guid? parentCommentId = null)
		{
			PostId = postId;
			CommentText = commentText;
			ParentCommentId = parentCommentId;
		}
	}
}
