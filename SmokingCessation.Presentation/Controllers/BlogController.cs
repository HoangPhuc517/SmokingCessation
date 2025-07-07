using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Application.Handlers.BlogHandler;
using SmokingCessation.Application.Queries;
using SmokingCessation.Application.Commands.Blog;
using SmokingCessation.Domain.Specifications;
using SmokingCessation.Domain.Base;
using SmokingCessation.Application.Queries.Blog;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/blog")]
    [ApiController]
    public class BlogController(ISender sender) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<string>> CreateBlog([FromBody] CreateBlogRequest createBlogRequest)
        {
            var command = new CreateBlogCommand(createBlogRequest);

            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpPatch]
        public async Task<ActionResult<BlogResponse>> UpdateBlog([FromBody] UpdateBlogRequest updateBlogRequest)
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

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> DeleteBlog(Guid id)
        {
            var command = new DeleteBlogCommand(id);
            var result = await sender.Send(command);
            return Ok(result);
        }
    }
}
