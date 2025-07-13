using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.NotificationDTO
{
    public class NotificationResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }
}
