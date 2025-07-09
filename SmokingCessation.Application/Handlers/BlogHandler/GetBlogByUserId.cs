using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.BlogHandler
{
    public class GetBlogByUserId : IRequestHandler<GetBlogByUserIdQuery, BasePaginatedList<BlogResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;

        public GetBlogByUserId(IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BasePaginatedList<BlogResponse>> Handle(GetBlogByUserIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = request.UserId ?? _userContextService.GetUserId();
                var query = _unitOfWork.GetRepository<BlogPost>()
                                       .Entities
                                       .Include(_ => _.User)
                                       .Where(_ => _.UserId == userId && !_.DeletedTime.HasValue);
                var paginatedList = await _unitOfWork.GetRepository<BlogPost>()
                                               .GetPagging(
                                                    query, 
                                                    request.Paging.PageIndex, 
                                                    request.Paging.PageSize
                                                    );
                return _mapper.Map<BasePaginatedList<BlogResponse>>(paginatedList);
            }
            catch
            {
                throw;
            }
        }
    }
}
