using MediatR;
using SmokingCessation.Application.DTOs.BlogDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
