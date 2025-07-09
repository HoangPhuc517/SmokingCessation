using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Comment
{
    public class DeleteCommentCommand : IRequest<string>
    {
        public Guid CommentId { get; set; }
        public DeleteCommentCommand(Guid commentId)
        {
            CommentId = commentId;
        }
    }
}
