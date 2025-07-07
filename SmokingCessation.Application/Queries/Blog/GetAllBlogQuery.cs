using MediatR;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
