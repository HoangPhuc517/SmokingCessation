
namespace SmokingCessation.Application.Queries.Blog
{
	public class GetAllBlogQuery : IRequest<BasePaginatedList<BlogResponse>>
    {
        public BlogSpecification BlogSpecifications { get; set; }
        public GetAllBlogQuery(BlogSpecification BlogSpecifications)
        {
            this.BlogSpecifications = BlogSpecifications ?? throw new ArgumentNullException(nameof(BlogSpecifications));
        }
    }
}
