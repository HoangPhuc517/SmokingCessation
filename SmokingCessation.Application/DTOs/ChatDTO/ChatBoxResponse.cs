using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.DTOs.ChatDTO
{
    public class ChatBoxResponse
    {
        public Guid Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTimeOffset? DeletedTime { get; set; }
        public string? DeletedBy { get; set; }
        public string Status { get; set; }
        public Guid UserId { get; set; }
        public Guid CoachId { get; set; }
        public ICollection<ChatMessageResponse> Messages { get; set; } = new List<ChatMessageResponse>();
    }
}
