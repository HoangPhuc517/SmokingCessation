using SmokingCessation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.ChatDTO
{
	public class CreateChatBoxRequest
	{
		public Guid CoachId { get; set; }
	}
}
