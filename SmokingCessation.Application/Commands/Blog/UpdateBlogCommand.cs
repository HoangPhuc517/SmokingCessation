

namespace SmokingCessation.Application.Commands.Blog
{
	public class UpdateBlogCommand : IRequest<BlogResponse>
    {
        public UpdateBlogRequest UpdateBlogRequest { get; set; }

        public UpdateBlogCommand(UpdateBlogRequest updateBlogRequest)
        {
            UpdateBlogRequest = updateBlogRequest ?? throw new ArgumentNullException(nameof(updateBlogRequest));
        }
    }
}
