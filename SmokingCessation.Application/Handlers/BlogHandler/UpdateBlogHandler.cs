using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using SmokingCessation.Application.Commands.Blog;
using SmokingCessation.Application.DTOs.BlogDTO;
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
    public class UpdateBlogHandler : IRequestHandler<UpdateBlogCommand, BlogResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateBlogHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BlogResponse> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var blog = await _unitOfWork.GetRepository<BlogPost>().GetByIdAsync(request.UpdateBlogRequest.Id);
                if (blog == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                blog.Title = request.UpdateBlogRequest.Title;
                blog.Content = request.UpdateBlogRequest.Content;
                blog.Image = request.UpdateBlogRequest.Image;
                blog.UpdateModifiedProperties(null, blog.UserId.ToString()); //Sua khi co CurrentUser.

                await _unitOfWork.GetRepository<BlogPost>().UpdateAsync(blog);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<BlogResponse>(blog);

            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
