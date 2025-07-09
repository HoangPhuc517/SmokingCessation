using SmokingCessation.Application.Queries.Comment;
using SmokingCessation.Domain.DTOs.CommentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.CommentHandler
{
    public class GetAllComentByBlogIdHandler : IRequestHandler<GetAllCommentByBlogIdQuery, BasePaginatedList<CommentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllComentByBlogIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<CommentResponse>> Handle(GetAllCommentByBlogIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.GetRepository<BlogComment>()
                                       .Entities
                                       .Where(c => c.PostId == request.BlogId && !c.DeletedTime.HasValue)
                                       .OrderByDescending(c => c.CreatedTime)
                                       .Include(c => c.User);
                var paginatedComments = await _unitOfWork.GetRepository<BlogComment>()
                                                   .GetPagging(
                                                       query: query,
                                                       index: request.CommentSpecifications.PageIndex,
                                                       pageSize: request.CommentSpecifications.PageSize
                                                   );

                return _mapper.Map<BasePaginatedList<CommentResponse>>(paginatedComments);
            }
            catch
            {
                throw;
            }
        }
    }
}
