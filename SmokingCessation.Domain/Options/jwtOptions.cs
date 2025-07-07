using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Options
{
	public class jwtOptions
	{
		public const string SectionName = "JWT";
		public string ValidIssuer { get; set; } = null!;
		public string ValidAudience { get; set; } = null!;
		public string Secret { get; set; } = null!;
	}
}
