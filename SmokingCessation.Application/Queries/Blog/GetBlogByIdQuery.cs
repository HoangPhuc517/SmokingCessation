
namespace SmokingCessation.Application.Queries.Blog
{
    public class GetBlogByIdQuery : IRequest<BlogResponse>
    {
        public Guid Id { get; set; }
        public GetBlogByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
