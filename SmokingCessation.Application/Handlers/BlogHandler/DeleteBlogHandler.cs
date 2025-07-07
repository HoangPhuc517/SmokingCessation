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
    public class DeleteBlogHandler : IRequestHandler<DeleteBlogCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBlogHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = _unitOfWork.GetRepository<BlogPost>().GetById(request.Id);

                if (blog == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                blog.UpdateIsDeleted(true, blog.UserId.ToString()); // CurrentUserID

                await _unitOfWork.GetRepository<BlogPost>().UpdateAsync(blog);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return SuccessMessages.SuccessMessageObjectDeleted;
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
