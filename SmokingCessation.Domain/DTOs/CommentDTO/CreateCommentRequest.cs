using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.CommentDTO
{
    public class CreateCommentRequest
    {
        public string CommentText { get; set; }
        public Guid? ParentID { get; set; }
        public Guid PostId { get; set; }
    }
}
