namespace SmokingCessation.Domain.DTOs.PostCommentDTO
{
    public class GroupCommentDTO
    {
        public Guid Id { get; set; }
        public string CommentText { get; set; }
        public int TotalReplies { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public CommenterDTO Commenter { get; set; }

    }

    public class CommenterDTO
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
