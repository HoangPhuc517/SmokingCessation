using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.DTOs.ChatDTO
{
    public class ChatMessageResponse
    {
        public Guid Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTimeOffset? DeletedTime { get; set; }
        public string? DeletedBy { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public Guid ChatBoxId { get; set; }
        public Guid SenderId { get; set; }
    }
}
