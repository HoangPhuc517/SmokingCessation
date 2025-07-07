using MediatR;
using SmokingCessation.Domain.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Blog
{
    public class DeleteBlogCommand : IRequest<string>
    {
        public Guid Id { get; set; }
        public DeleteBlogCommand(Guid id)
        {
            Id = id;
        }
    }
}
