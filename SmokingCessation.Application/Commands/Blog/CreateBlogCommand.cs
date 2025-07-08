

namespace SmokingCessation.Application.Commands.Blog
{
    public class CreateBlogCommand : IRequest<string>
    {
        public CreateBlogRequest CreateBlogRequest { get; set; }
        public CreateBlogCommand(CreateBlogRequest createBlogRequest)
        {
            CreateBlogRequest = createBlogRequest ?? throw new ArgumentNullException(nameof(createBlogRequest));
        }
    }
}
