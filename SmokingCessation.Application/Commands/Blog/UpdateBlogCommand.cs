using MediatR;
using SmokingCessation.Application.DTOs.BlogDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
