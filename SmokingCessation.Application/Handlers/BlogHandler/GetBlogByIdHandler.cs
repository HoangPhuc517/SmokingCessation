using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Application.Queries.Blog;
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
    public class GetBlogByIdHandler : IRequestHandler<GetBlogByIdQuery, BlogResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetBlogByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BlogResponse> Handle(GetBlogByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var blog = await _unitOfWork.GetRepository<BlogPost>()
                                      .FindByAndInclude(param: _ => _.Id == request.Id,
                                                        include: _ => _.BlogComments);

                if (blog == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                return _mapper.Map<BlogResponse>(blog);
            }
            catch
            {
                throw;
            }
        }
    }
}
