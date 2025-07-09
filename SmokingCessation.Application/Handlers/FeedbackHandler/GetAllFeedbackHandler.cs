
using SmokingCessation.Application.Queries.Feedback;

namespace SmokingCessation.Application.Handlers.Feedback
{
    public class GetAllFeedbackHandler : IRequestHandler<GetAllFeedbackQuery, BasePaginatedList<FeedbackResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMapper _mapper;
        public GetAllFeedbackHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<FeedbackResponse>> Handle(GetAllFeedbackQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<Domain.Entities.Feedback>();
            var query = repo.Entities
                .Include(c => c.User)
                .Where(c => !c.DeletedTime.HasValue);

            // ✳️ Sắp xếp theo tham số "Sort"
            if (!string.IsNullOrWhiteSpace(request.SpecParams.Sort))
            {
                switch (request.SpecParams.Sort.ToLower())
                {
                    case "ratingasc":
                        query = query.OrderBy(f => f.Rating);
                        break;
                    case "ratingdesc":
                        query = query.OrderByDescending(f => f.Rating);
                        break;                   
                    default:                       
                        query = query.OrderByDescending(f => f.CreatedTime);
                        break;
                }
            }
            else
            {               
                query = query.OrderByDescending(f => f.CreatedTime);
            }           
            var list = await repo.GetPagging(query, request.SpecParams.PageIndex, request.SpecParams.PageSize);
            var result = _mapper.Map<BasePaginatedList<FeedbackResponse>>(list);
            return result;
        }
    }
}
