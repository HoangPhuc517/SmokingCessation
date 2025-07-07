using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Application.Handlers.BlogHandler;
using SmokingCessation.Application.Queries;
using SmokingCessation.Application.Queries.Blog;
using SmokingCessation.Domain.Specifications;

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
    }
}
