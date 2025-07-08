
namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class GetAllChatBoxHandler : IRequestHandler<GetAllChatBoxQuery, List<ChatBoxResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllChatBoxHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<ChatBoxResponse>> Handle(GetAllChatBoxQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var listDb = await _unitOfWork.GetRepository<ChatBox>()
                                        .Entities
                                        .Where(x => x.UserId == request.UserId
                                                 || x.CoachId == request.UserId
                                                 && !x.DeletedTime.HasValue)
                                        .OrderByDescending(_ => _.CreatedTime)
                                        .ToListAsync();
                return _mapper.Map<List<ChatBoxResponse>>(listDb);
            }
            catch
            {
                throw;
            }
        }
    }
}
