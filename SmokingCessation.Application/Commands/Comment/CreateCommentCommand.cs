using SmokingCessation.Domain.DTOs.CommentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Comment
{
    public class CreateCommentCommand : IRequest<string>
    {
        public CreateCommentRequest CreateCommentRequest { get; set; }
        public CreateCommentCommand(CreateCommentRequest createCommentRequest)
        {
            CreateCommentRequest = createCommentRequest ?? throw new ArgumentNullException(nameof(createCommentRequest));
        }
    }
}
