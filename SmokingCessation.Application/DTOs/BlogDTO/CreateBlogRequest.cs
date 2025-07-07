using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.DTOs.BlogDTO
{
    public class CreateBlogRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Image { get; set; }
        public int CommentsCount { get; set; }
        public Guid UserId { get; set; }
    }
}
