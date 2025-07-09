using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class GetAllMessageByChatIdHandler : IRequestHandler<GetAllMessageByChatIdQuery, BasePaginatedList<ChatMessageResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;

        public GetAllMessageByChatIdHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task<BasePaginatedList<ChatMessageResponse>> Handle(GetAllMessageByChatIdQuery request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var listDb = _unitOfWork.GetRepository<Message>()
                                        .Entities
                                        .Where(m => m.ChatBoxId == request.ChatId)
                                        .OrderByDescending(m => m.CreatedTime);
                var lastMessage = listDb.FirstOrDefault();
                if (lastMessage != null && lastMessage.IsRead == false)
                {
                    lastMessage.IsRead = true;
                    _unitOfWork.GetRepository<Message>().Update(lastMessage);
                    await _unitOfWork.SaveAsync();
                }

                var paginatedMessages = await _unitOfWork.GetRepository<Message>()
                    .GetPagging(
                        query: listDb,
                        index: request.InputPaging.PageIndex,
                        pageSize: request.InputPaging.PageSize
                    );
                _unitOfWork.CommitTransaction();

                return _mapper.Map<BasePaginatedList<ChatMessageResponse>>(paginatedMessages);

            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
