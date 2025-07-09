using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Blog
{
    public class GetBlogByUserIdQuery : IRequest<BasePaginatedList<BlogResponse>>
    {
        public Guid? UserId { get; set; }
        public BaseInputPaging Paging { get; set; }
        public GetBlogByUserIdQuery(Guid? userId, BaseInputPaging paging)
        {
            UserId = userId;
            Paging = paging ; 
        }
    }
}
