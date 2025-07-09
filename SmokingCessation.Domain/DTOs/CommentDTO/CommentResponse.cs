using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.CommentDTO
{
    public class CommentResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string CommentText { get; set; }
        public string Name { get; set; }
        public string? Image { get; set; }
    }
}
