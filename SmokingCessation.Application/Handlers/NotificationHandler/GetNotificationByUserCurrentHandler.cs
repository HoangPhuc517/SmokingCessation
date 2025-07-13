using SmokingCessation.Application.Queries.Notification;
using SmokingCessation.Domain.DTOs.NotificationDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.NotificationHandler
{
    public class GetNotificationByUserCurrentHandler : IRequestHandler<GetAllNotificationByCurrentUserQuery, BasePaginatedList<NotificationResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        public GetNotificationByUserCurrentHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<NotificationResponse>> Handle(GetAllNotificationByCurrentUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                var query = _unitOfWork.GetRepository<Notification>()
                                       .Entities
                                       .Where(x => x.UserId == userId);
                var paginatedList = await _unitOfWork.GetRepository<Notification>()
                                               .GetPagging(query, request.Paging.PageIndex, request.Paging.PageSize);

                return _mapper.Map<BasePaginatedList<NotificationResponse>>(paginatedList);
                
            }
            catch
            {
                throw;
            }
        }
    }
}
