using SmokingCessation.Domain.DTOs.CommentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Comment
{
    public class GetAllCommentByBlogIdQuery : IRequest<BasePaginatedList<CommentResponse>>
    {
        public Guid BlogId { get; set; }
        public BaseInputPaging CommentSpecifications { get; set; }
        public GetAllCommentByBlogIdQuery(Guid blogId, BaseInputPaging commentSpecifications)
        {
            CommentSpecifications = commentSpecifications ?? throw new ArgumentNullException(nameof(commentSpecifications));
            BlogId = blogId ;
        }
    }
}
