using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.ChatDTO
{
    public class ChatBoxCustomResponse
    {
        public Guid Id { get; set; }
        public string? Avatar { get; set; }
        public string Name { get; set; }
        public string? LastMessage {  get; set; }
        public DateTimeOffset? CreateTime { get; set; }
        public bool? IsRead { get; set; }

    }
}
