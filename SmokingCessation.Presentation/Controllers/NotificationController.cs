using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Queries.Notification;
using SmokingCessation.Domain.DTOs.NotificationDTO;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/notification")]
    [ApiController]
    public class NotificationController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<NotificationResponse>>> GetAllNotifications([FromQuery] BaseInputPaging paging)
        {
            var query = new GetAllNotificationByCurrentUserQuery(paging);
            var response = await sender.Send(query);
            return Ok(response);
        }
    }
}
