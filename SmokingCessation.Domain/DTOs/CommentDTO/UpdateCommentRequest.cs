using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.CommentDTO
{
    public class UpdateCommentRequest
    {
        public Guid Id { get; set; }
        public string CommentText { get; set; }
    }
}
