
namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class GetAllChatBoxHandler : IRequestHandler<GetAllChatBoxQuery, BasePaginatedList<ChatBoxCustomResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;

        public GetAllChatBoxHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<BasePaginatedList<ChatBoxCustomResponse>> Handle(GetAllChatBoxQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();

                var listDb = _unitOfWork.GetRepository<ChatBox>()
                                        .Entities
                                        .Include(_ => _.Messages)
                                        .Include(_ => _.Coach)
                                        .Include(_ => _.User)
                                        .Where(x => x.UserId == userId
                                                 || x.CoachId == userId
                                                 && !x.DeletedTime.HasValue)
                                        .OrderByDescending(_ => _.CreatedTime);

                var paginatedList = await _unitOfWork.GetRepository<ChatBox>()
                    .GetPagging(
                        query: listDb,
                        index: request.BaseInputPaging.PageIndex,
                        pageSize: request.BaseInputPaging.PageSize
                    );

                var listChatBoxCustomResp = new List<ChatBoxCustomResponse>();

                foreach (var x in paginatedList.Items)
                {
                    string? imageUrl = null;
                    string name = string.Empty;
                    if (userId == x.UserId)
                    {
                        imageUrl = x.Coach.AvatarUrl;
                        name = x.Coach.FirstName + " " + x.Coach.LastName;
                    } 
                    else if (userId == x.CoachId)
                    {
                        imageUrl = x.User.AvatarUrl;
                        name = x.User.FirstName + " " + x.User.LastName;
                    }

                    var lastMessage = x.Messages.OrderBy(_ => _.CreatedTime)
                                                .LastOrDefault();

                    var item = new ChatBoxCustomResponse
                    {
                        Id = x.Id,
                        Avatar = imageUrl,
                        Name = name,
                        LastMessage = lastMessage?.Content ?? null,
                        CreateTime = lastMessage?.CreatedTime ?? null,
                        IsRead = lastMessage?.IsRead ?? null,
                    };
                    listChatBoxCustomResp.Add(item);
                }

                var paginatedResponse = new BasePaginatedList<ChatBoxCustomResponse>
                    (
                        items: listChatBoxCustomResp,
                        count: paginatedList.TotalItems,
                        pageNumber: request.BaseInputPaging.PageIndex,
                        pageSize: request.BaseInputPaging.PageSize
                    );

                return paginatedResponse;
            }
            catch
            {
                throw;
            }
        }
    }
}
