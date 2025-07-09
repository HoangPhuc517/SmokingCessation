using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.ChatDTO
{
	public class ChatMessageResponse
	{
		public Guid Id { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public string Content { get; set; }
		public Guid ChatBoxId { get; set; }
		public Guid SenderId { get; set; }
	}
}
