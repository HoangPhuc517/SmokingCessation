using AutoMapper;
using MediatR;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Application.Queries.Blog;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class GetAllBlogHandler : IRequestHandler<GetAllBlogQuery, BasePaginatedList<BlogResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllBlogHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<BlogResponse>> Handle(GetAllBlogQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.GetRepository<BlogPost>().Entities;

                if (!string.IsNullOrWhiteSpace(request.BlogSpecifications.Search))
                {
                    var searchTerm = request.BlogSpecifications.Search.ToLower();
                    query = query.Where(b => b.Title.ToLower().Contains(searchTerm));
                }
                if (request.BlogSpecifications.IsDelete.HasValue)
                {
                    if (request.BlogSpecifications.IsDelete.Value is true)
                    {
                        query = query.Where(b => b.DeletedTime.HasValue);
                    } else
                    {
                        query = query.Where(b => !b.DeletedTime.HasValue);
                    }
                }

                query = query
                    .OrderByDescending(b => b.CreatedTime)
                    .ThenByDescending(b => b.LastUpdatedTime);

                var paginatedBlogs = await _unitOfWork.GetRepository<BlogPost>()
                    .GetPagging(
                    query: query,
                    index: request.BlogSpecifications.PageIndex,
                    pageSize: request.BlogSpecifications.PageSize
                );

                return _mapper.Map<BasePaginatedList<BlogResponse>>(paginatedBlogs);

            }
            catch
            {
                throw;
            }
        }
    }
}
