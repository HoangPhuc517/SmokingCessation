using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.BlogDTO
{
	public class CreateBlogRequest
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public IFormFile? Image { get; set; }

    }
}
