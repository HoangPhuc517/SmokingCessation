using MediatR;
using SmokingCessation.Application.DTOs.BlogDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
