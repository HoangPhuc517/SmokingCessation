using SmokingCessation.Domain.DTOs.CommentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Comment
{
    public class UpdateCommentCommand : IRequest<string>
    {
        public UpdateCommentRequest UpdateCommentRequest { get; set; }
        public UpdateCommentCommand(UpdateCommentRequest updateCommentRequest)
        {
            UpdateCommentRequest = updateCommentRequest ?? throw new ArgumentNullException(nameof(updateCommentRequest));
        }
    }
}
