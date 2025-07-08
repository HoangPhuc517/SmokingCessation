using SmokingCessation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.DTOs.ChatDTO
{
    public class CreateChatBoxRequest
    {
        public ChatBoxStatus Status { get; set; }
        public Guid UserId { get; set; }
        public Guid CoachId { get; set; }
    }
}
