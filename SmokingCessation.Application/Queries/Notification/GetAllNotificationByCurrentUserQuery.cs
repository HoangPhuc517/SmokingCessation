using SmokingCessation.Domain.DTOs.NotificationDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Notification
{
    public class GetAllNotificationByCurrentUserQuery : IRequest<BasePaginatedList<NotificationResponse>>
    {
        public BaseInputPaging Paging { get; set; }
        public GetAllNotificationByCurrentUserQuery(BaseInputPaging paging)
        {
            Paging = paging;
        }
    }
}
