using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using SmokingCessation.Application.Commands.Blog;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class CreateBlogHandler : IRequestHandler<CreateBlogCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateBlogHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<string> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = _mapper.Map<BlogPost>(request.CreateBlogRequest);
                blog.CreatedBy = request.CreateBlogRequest.UserId.ToString(); // CurrentUserID

                if (blog == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageObjectNull);

                await _unitOfWork.GetRepository<BlogPost>().InsertAsync(blog);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return blog.Id.ToString();
            }
            catch 
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
