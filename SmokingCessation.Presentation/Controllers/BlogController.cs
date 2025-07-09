

using SmokingCessation.Application.Commands.Comment;
using SmokingCessation.Application.Queries.Comment;
using SmokingCessation.Domain.DTOs.CommentDTO;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/blog")]
    [ApiController]
    public class BlogController(ISender sender) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<string>> CreateBlog([FromForm] CreateBlogRequest createBlogRequest)
        {
            var command = new CreateBlogCommand(createBlogRequest);

            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpPatch]
        public async Task<ActionResult<BlogResponse>> UpdateBlog([FromForm] UpdateBlogRequest updateBlogRequest)
        {
            var command = new UpdateBlogCommand(updateBlogRequest);
            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<BlogResponse>>> GetAllBlogs([FromQuery] BlogSpecification blogSpecParams)
        {
            var query = new GetAllBlogQuery(blogSpecParams);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BlogResponse>> GetBlogById(Guid id)
        {
            var query = new GetBlogByIdQuery(id);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("user")]
        public async Task<ActionResult<BasePaginatedList<BlogResponse>>> GetBlogsByUserId (Guid? id,[FromQuery] BaseInputPaging paging)
        {
            var query = new GetBlogByUserIdQuery(id, paging);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> DeleteBlog(Guid id)
        {
            var command = new DeleteBlogCommand(id);
            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpPost("comment")]
        public async Task<ActionResult<string>> CreateComment(CreateCommentRequest createCommentRequest)
        {
            var command = new CreateCommentCommand(createCommentRequest);
            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpPatch("comment")]
        public async Task<ActionResult<string>> UpdateComment(UpdateCommentRequest updateCommentRequest)
        {
            var command = new UpdateCommentCommand(updateCommentRequest);
            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpGet("{id}/comment")]
        public async Task<ActionResult<BasePaginatedList<CommentResponse>>> GetCommentsByBlogId(Guid id, [FromQuery] BaseInputPaging commentSpecParams)
        {
            var query = new GetAllCommentByBlogIdQuery(id, commentSpecParams);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpDelete("comment/{id}")]
        public async Task<ActionResult<string>> DeleteComment(Guid id)
        {
            var command = new DeleteCommentCommand(id);
            var result = await sender.Send(command);
            return Ok(result);
        }
    }
}
