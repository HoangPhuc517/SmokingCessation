

namespace SmokingCessation.Application.Commands.Blog
{
    public class DeleteBlogCommand : IRequest<string>
    {
        public Guid Id { get; set; }
        public DeleteBlogCommand(Guid id)
        {
            Id = id;
        }
    }
}
